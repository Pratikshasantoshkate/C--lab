using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

// HTTP Request model
class HttpRequest
{
    public string Method { get; set; }
    public string Path { get; set; }
    public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    public Dictionary<string, string> QueryParams { get; set; } = new Dictionary<string, string>();
    public string Body { get; set; }

    public override string ToString() => $"{Method} {Path}";
}

// HTTP Response model
class HttpResponse
{
    public int StatusCode { get; set; } = 200;
    public string StatusText { get; set; } = "OK";
    public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    public string Body { get; set; } = "";
    public string ContentType { get; set; } = "text/plain";

    public static HttpResponse Ok(string body, string contentType = "text/plain") =>
        new HttpResponse { StatusCode = 200, Body = body, ContentType = contentType };

    public static HttpResponse Json(string json) =>
        new HttpResponse { StatusCode = 200, Body = json, ContentType = "application/json" };

    public static HttpResponse NotFound(string message = "Not Found") =>
        new HttpResponse { StatusCode = 404, StatusText = "Not Found", Body = message };

    public static HttpResponse BadRequest(string message = "Bad Request") =>
        new HttpResponse { StatusCode = 400, StatusText = "Bad Request", Body = message };

    public static HttpResponse Created(string body) =>
        new HttpResponse { StatusCode = 201, StatusText = "Created", Body = body };
}

// Route handler delegate
delegate HttpResponse RouteHandler(HttpRequest request);

// Mini Web Server
class MiniWebServer
{
    private HttpListener listener;
    private Dictionary<(string method, string path), RouteHandler> routes = new Dictionary<(string, string), RouteHandler>();
    private List<Func<HttpRequest, HttpResponse, HttpResponse>> middlewares = new List<Func<HttpRequest, HttpResponse, HttpResponse>>();
    private CancellationTokenSource cts = new CancellationTokenSource();
    private int requestCount = 0;
    private string baseUrl;

    public MiniWebServer(string url = "http://localhost:8080/")
    {
        baseUrl = url;
        listener = new HttpListener();
        listener.Prefixes.Add(url);
    }

    public void Get(string path, RouteHandler handler) => routes[("GET", path)] = handler;
    public void Post(string path, RouteHandler handler) => routes[("POST", path)] = handler;
    public void Delete(string path, RouteHandler handler) => routes[("DELETE", path)] = handler;

    public void Use(Func<HttpRequest, HttpResponse, HttpResponse> middleware) => middlewares.Add(middleware);

    private HttpRequest ParseRequest(HttpListenerRequest req)
    {
        var request = new HttpRequest
        {
            Method = req.HttpMethod,
            Path = req.Url.AbsolutePath
        };

        // Parse query params
        foreach (string key in req.QueryString.AllKeys ?? Array.Empty<string>())
            if (key != null) request.QueryParams[key] = req.QueryString[key];

        // Parse headers
        foreach (string key in req.Headers.AllKeys ?? Array.Empty<string>())
            if (key != null) request.Headers[key] = req.Headers[key];

        // Read body
        if (req.HasEntityBody)
            using (var reader = new StreamReader(req.InputStream, req.ContentEncoding))
                request.Body = reader.ReadToEnd();

        return request;
    }

    private void SendResponse(HttpListenerResponse res, HttpResponse response)
    {
        res.StatusCode = response.StatusCode;
        res.StatusDescription = response.StatusText;
        res.ContentType = response.ContentType + "; charset=utf-8";

        foreach (var header in response.Headers)
            res.Headers[header.Key] = header.Value;

        byte[] buffer = Encoding.UTF8.GetBytes(response.Body);
        res.ContentLength64 = buffer.Length;
        res.OutputStream.Write(buffer, 0, buffer.Length);
        res.OutputStream.Close();
    }

    public async Task StartAsync()
    {
        listener.Start();
        Console.WriteLine($"  [Server] Listening on {baseUrl}");
        Console.WriteLine($"  [Server] Press Ctrl+C to stop\n");

        while (!cts.Token.IsCancellationRequested)
        {
            try
            {
                HttpListenerContext context = await listener.GetContextAsync();
                _ = Task.Run(() => HandleRequest(context));
            }
            catch (HttpListenerException) { break; }
        }
    }

    private void HandleRequest(HttpListenerContext context)
    {
        HttpRequest request = ParseRequest(context.Request);
        int reqNum = Interlocked.Increment(ref requestCount);

        Console.WriteLine($"  [#{reqNum}] {request.Method} {request.Path}");

        HttpResponse response;
        var key = (request.Method, request.Path);

        if (routes.TryGetValue(key, out RouteHandler handler))
        {
            try { response = handler(request); }
            catch (Exception ex) { response = new HttpResponse { StatusCode = 500, StatusText = "Internal Server Error", Body = ex.Message }; }
        }
        else
        {
            response = HttpResponse.NotFound($"Route not found: {request.Method} {request.Path}");
        }

        // Apply middleware
        foreach (var mw in middlewares)
            response = mw(request, response);

        Console.WriteLine($"  [#{reqNum}] -> {response.StatusCode} {response.StatusText}");
        SendResponse(context.Response, response);
    }

    public void Stop()
    {
        cts.Cancel();
        listener.Stop();
        Console.WriteLine("  [Server] Stopped.");
    }
}

// In-memory data store for demo API
class TodoStore
{
    private Dictionary<int, (int id, string title, bool done)> todos = new Dictionary<int, (int, string, bool)>();
    private int nextId = 1;

    public string GetAll() =>
        "[" + string.Join(",", todos.Values.Select(t => $"{{\"id\":{t.id},\"title\":\"{t.title}\",\"done\":{t.done.ToString().ToLower()}}}")) + "]";

    public string Add(string title)
    {
        int id = nextId++;
        todos[id] = (id, title, false);
        return $"{{\"id\":{id},\"title\":\"{title}\",\"done\":false}}";
    }

    public bool Complete(int id)
    {
        if (!todos.ContainsKey(id)) return false;
        var t = todos[id];
        todos[id] = (t.id, t.title, true);
        return true;
    }

    public bool Delete(int id) => todos.Remove(id);
    public int Count => todos.Count;
}

class MiniWebServerApp
{
    static void Main()
    {
        Console.WriteLine("=== Mini Web Server (REST API Demo) ===\n");
        Console.WriteLine("This demo shows a working HTTP server with REST endpoints.");
        Console.WriteLine("To test, run the program and use a browser or curl:\n");

        // Show what the server would handle
        Console.WriteLine("Registered Routes:");
        Console.WriteLine("  GET    /              -> Welcome message");
        Console.WriteLine("  GET    /health         -> Health check");
        Console.WriteLine("  GET    /todos          -> List all todos");
        Console.WriteLine("  POST   /todos          -> Create todo (body: title=...)");
        Console.WriteLine("  DELETE /todos          -> Delete todo (query: id=...)");
        Console.WriteLine("  GET    /stats          -> Server statistics");

        // Simulate request handling without actually starting the server
        Console.WriteLine("\n--- Simulated Request Handling ---\n");

        TodoStore store = new TodoStore();
        MiniWebServer server = new MiniWebServer("http://localhost:8080/");

        // Register routes
        server.Get("/", req => HttpResponse.Ok("Welcome to Mini Web Server! v1.0"));

        server.Get("/health", req => HttpResponse.Json("{\"status\":\"healthy\",\"uptime\":\"running\"}"));

        server.Get("/todos", req => HttpResponse.Json(store.GetAll()));

        server.Post("/todos", req =>
        {
            if (string.IsNullOrEmpty(req.Body)) return HttpResponse.BadRequest("Title required.");
            string title = req.Body.Replace("title=", "");
            string created = store.Add(title);
            return HttpResponse.Created(created);
        });

        server.Delete("/todos", req =>
        {
            if (!req.QueryParams.TryGetValue("id", out string idStr) || !int.TryParse(idStr, out int id))
                return HttpResponse.BadRequest("Valid id required.");
            return store.Delete(id) ? HttpResponse.Ok("Deleted.") : HttpResponse.NotFound("Todo not found.");
        });

        server.Get("/stats", req => HttpResponse.Json($"{{\"todos\":{store.Count}}}"));

        // Add logging middleware
        server.Use((req, res) =>
        {
            res.Headers["X-Server"] = "MiniWebServer/1.0";
            res.Headers["X-Request-Path"] = req.Path;
            return res;
        });

        // Simulate requests
        var simulatedRequests = new[]
        {
            new HttpRequest { Method = "GET",    Path = "/" },
            new HttpRequest { Method = "GET",    Path = "/health" },
            new HttpRequest { Method = "POST",   Path = "/todos", Body = "title=Buy groceries" },
            new HttpRequest { Method = "POST",   Path = "/todos", Body = "title=Write code" },
            new HttpRequest { Method = "POST",   Path = "/todos", Body = "title=Exercise" },
            new HttpRequest { Method = "GET",    Path = "/todos" },
            new HttpRequest { Method = "DELETE", Path = "/todos", QueryParams = new Dictionary<string, string> { ["id"] = "2" } },
            new HttpRequest { Method = "GET",    Path = "/todos" },
            new HttpRequest { Method = "GET",    Path = "/stats" },
            new HttpRequest { Method = "GET",    Path = "/notfound" },
        };

        Console.WriteLine("Simulating HTTP requests:\n");
        foreach (var req in simulatedRequests)
        {
            Console.WriteLine($"  Request:  {req.Method} {req.Path}{(req.Body != null ? $" [{req.Body}]" : "")}{(req.QueryParams.Count > 0 ? $" ?{string.Join("&", req.QueryParams.Select(kv => $"{kv.Key}={kv.Value}"))}" : "")}");

            // Manually invoke route handler
            HttpResponse response;
            var routes = new Dictionary<(string, string), Func<HttpRequest, HttpResponse>>
            {
                [("GET", "/")] = r => HttpResponse.Ok("Welcome to Mini Web Server! v1.0"),
                [("GET", "/health")] = r => HttpResponse.Json("{\"status\":\"healthy\"}"),
                [("GET", "/todos")] = r => HttpResponse.Json(store.GetAll()),
                [("POST", "/todos")] = r => {
                    if (string.IsNullOrEmpty(r.Body)) return HttpResponse.BadRequest("Title required.");
                    return HttpResponse.Created(store.Add(r.Body.Replace("title=", "")));
                },
                [("DELETE", "/todos")] = r => {
                    if (!r.QueryParams.TryGetValue("id", out string idStr) || !int.TryParse(idStr, out int id))
                        return HttpResponse.BadRequest("Valid id required.");
                    return store.Delete(id) ? HttpResponse.Ok("Deleted.") : HttpResponse.NotFound("Todo not found.");
                },
                [("GET", "/stats")] = r => HttpResponse.Json($"{{\"todos\":{store.Count}}}"),
            };

            if (routes.TryGetValue((req.Method, req.Path), out var handler))
                response = handler(req);
            else
                response = HttpResponse.NotFound($"Route not found: {req.Method} {req.Path}");

            Console.WriteLine($"  Response: {response.StatusCode} {response.StatusText} | {response.Body}");
            Console.WriteLine();
        }

        Console.WriteLine("To run as a real server, call: await server.StartAsync()");
        Console.WriteLine("(Requires admin/elevated privileges for port binding on Windows)");
    }
}
