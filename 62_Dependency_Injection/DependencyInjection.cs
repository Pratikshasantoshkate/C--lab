using System;
using System.Collections.Generic;

// Interfaces (abstractions)
interface IEmailService
{
    void SendEmail(string to, string subject, string body);
}

interface ISMSService
{
    void SendSMS(string phone, string message);
}

interface IUserRepository
{
    User GetById(int id);
    void Save(User user);
    List<User> GetAll();
}

// Models
class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
}

// Concrete implementations
class ConsoleEmailService : IEmailService
{
    public void SendEmail(string to, string subject, string body)
        => Console.WriteLine($"[EMAIL] To: {to} | Subject: {subject} | Body: {body}");
}

class ConsoleSMSService : ISMSService
{
    public void SendSMS(string phone, string message)
        => Console.WriteLine($"[SMS] To: {phone} | {message}");
}

class InMemoryUserRepository : IUserRepository
{
    private Dictionary<int, User> store = new Dictionary<int, User>();

    public User GetById(int id) => store.TryGetValue(id, out User u) ? u : null;
    public void Save(User user) => store[user.Id] = user;
    public List<User> GetAll() => new List<User>(store.Values);
}

// Service that depends on abstractions (Constructor Injection)
class UserService
{
    private readonly IUserRepository _repo;
    private readonly IEmailService _email;
    private readonly ISMSService _sms;

    public UserService(IUserRepository repo, IEmailService email, ISMSService sms)
    {
        _repo = repo;
        _email = email;
        _sms = sms;
    }

    public void RegisterUser(User user)
    {
        _repo.Save(user);
        _email.SendEmail(user.Email, "Welcome!", $"Hello {user.Name}, welcome to our platform!");
        _sms.SendSMS(user.Phone, $"Hi {user.Name}! Your account is ready.");
        Console.WriteLine($"  User '{user.Name}' registered successfully.");
    }

    public void NotifyAll(string message)
    {
        foreach (User user in _repo.GetAll())
            _email.SendEmail(user.Email, "Announcement", message);
    }
}

// Simple DI Container
class DIContainer
{
    private Dictionary<Type, Func<object>> registrations = new Dictionary<Type, Func<object>>();

    public void Register<TInterface, TImpl>() where TImpl : TInterface, new()
        => registrations[typeof(TInterface)] = () => new TImpl();

    public T Resolve<T>()
    {
        if (registrations.TryGetValue(typeof(T), out Func<object> factory))
            return (T)factory();
        throw new InvalidOperationException($"Type {typeof(T).Name} not registered.");
    }
}

class DependencyInjection
{
    static void Main()
    {
        // Manual DI
        Console.WriteLine("=== Manual Dependency Injection ===\n");

        IUserRepository repo = new InMemoryUserRepository();
        IEmailService email = new ConsoleEmailService();
        ISMSService sms = new ConsoleSMSService();

        UserService service = new UserService(repo, email, sms);

        service.RegisterUser(new User { Id = 1, Name = "Alice", Email = "alice@test.com", Phone = "+1234567890" });
        Console.WriteLine();
        service.RegisterUser(new User { Id = 2, Name = "Bob", Email = "bob@test.com", Phone = "+0987654321" });

        Console.WriteLine("\nNotifying all users:");
        service.NotifyAll("System maintenance on Sunday 2AM-4AM.");

        // Simple DI Container
        Console.WriteLine("\n=== Simple DI Container ===");
        DIContainer container = new DIContainer();
        container.Register<IEmailService, ConsoleEmailService>();
        container.Register<ISMSService, ConsoleSMSService>();

        IEmailService resolvedEmail = container.Resolve<IEmailService>();
        resolvedEmail.SendEmail("test@test.com", "Test", "Container resolved this!");
    }
}
