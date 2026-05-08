using System;
using System.Collections.Generic;
using System.Linq;

class Candidate
{
    public int Id { get; }
    public string Name { get; }
    public string Party { get; }
    public int Votes { get; private set; }

    public Candidate(int id, string name, string party)
    {
        Id = id; Name = name; Party = party; Votes = 0;
    }

    public void AddVote() => Votes++;
    public override string ToString() => $"[{Id}] {Name} ({Party})";
}

class Voter
{
    public string VoterId { get; }
    public string Name { get; }
    public bool HasVoted { get; private set; }

    public Voter(string id, string name) { VoterId = id; Name = name; }

    public bool Vote(VotingSystem system, int candidateId)
    {
        if (HasVoted)
        {
            Console.WriteLine($"  [Error] {Name} has already voted!");
            return false;
        }
        bool result = system.CastVote(VoterId, candidateId);
        if (result) HasVoted = true;
        return result;
    }
}

class VotingSystem
{
    private Dictionary<int, Candidate> candidates = new Dictionary<int, Candidate>();
    private HashSet<string> votedVoters = new HashSet<string>();
    private List<(string voterId, int candidateId, DateTime time)> auditLog = new List<(string, int, DateTime)>();
    private bool isOpen = false;
    private string electionName;

    public VotingSystem(string electionName) => this.electionName = electionName;

    public void AddCandidate(Candidate c) => candidates[c.Id] = c;

    public void OpenPolls()
    {
        isOpen = true;
        Console.WriteLine($"  [System] Polls OPENED for '{electionName}'");
    }

    public void ClosePolls()
    {
        isOpen = false;
        Console.WriteLine($"  [System] Polls CLOSED for '{electionName}'");
    }

    public bool CastVote(string voterId, int candidateId)
    {
        if (!isOpen)
        {
            Console.WriteLine("  [Error] Polls are not open.");
            return false;
        }
        if (votedVoters.Contains(voterId))
        {
            Console.WriteLine($"  [Error] Voter {voterId} already voted.");
            return false;
        }
        if (!candidates.ContainsKey(candidateId))
        {
            Console.WriteLine($"  [Error] Candidate {candidateId} not found.");
            return false;
        }

        candidates[candidateId].AddVote();
        votedVoters.Add(voterId);
        auditLog.Add((voterId, candidateId, DateTime.Now));
        Console.WriteLine($"  [Vote] Voter {voterId} voted for {candidates[candidateId].Name}");
        return true;
    }

    public void PrintResults()
    {
        int totalVotes = candidates.Values.Sum(c => c.Votes);
        Console.WriteLine($"\n{'=',45}");
        Console.WriteLine($"  ELECTION RESULTS: {electionName}");
        Console.WriteLine($"{'=',45}");
        Console.WriteLine($"  Total Votes Cast: {totalVotes}");
        Console.WriteLine($"  Voter Turnout:    {votedVoters.Count} voters");
        Console.WriteLine($"\n  {'Candidate',-20} {'Party',-15} {'Votes',6} {'%',7}");
        Console.WriteLine($"  {new string('-', 52)}");

        foreach (var c in candidates.Values.OrderByDescending(c => c.Votes))
        {
            double pct = totalVotes > 0 ? (double)c.Votes / totalVotes * 100 : 0;
            string bar = new string('█', (int)(pct / 5));
            Console.WriteLine($"  {c.Name,-20} {c.Party,-15} {c.Votes,6} {pct,6:F1}% {bar}");
        }

        var winner = candidates.Values.OrderByDescending(c => c.Votes).First();
        Console.WriteLine($"\n  🏆 WINNER: {winner.Name} ({winner.Party}) with {winner.Votes} votes");
    }

    public void PrintAuditLog()
    {
        Console.WriteLine("\n--- Audit Log ---");
        auditLog.ForEach(e => Console.WriteLine($"  {e.time:HH:mm:ss} | Voter:{e.voterId} | Candidate:{candidates[e.candidateId].Name}"));
    }
}

class VotingSystemApp
{
    static void Main()
    {
        Console.WriteLine("=== Electronic Voting System ===\n");

        VotingSystem system = new VotingSystem("City Mayor Election 2025");

        // Add candidates
        system.AddCandidate(new Candidate(1, "Alice Johnson", "Progressive"));
        system.AddCandidate(new Candidate(2, "Bob Williams", "Conservative"));
        system.AddCandidate(new Candidate(3, "Carol Davis", "Independent"));

        // Register voters
        List<Voter> voters = new List<Voter>
        {
            new Voter("V001", "John Smith"),
            new Voter("V002", "Jane Doe"),
            new Voter("V003", "Mike Brown"),
            new Voter("V004", "Sarah Wilson"),
            new Voter("V005", "Tom Harris"),
            new Voter("V006", "Lisa Martin"),
            new Voter("V007", "David Lee"),
            new Voter("V008", "Emma Clark"),
        };

        system.OpenPolls();
        Console.WriteLine();

        // Simulate voting
        int[] choices = { 1, 2, 1, 3, 1, 2, 1, 3 };
        for (int i = 0; i < voters.Count; i++)
            voters[i].Vote(system, choices[i]);

        // Test double voting
        Console.WriteLine("\nAttempting double vote:");
        voters[0].Vote(system, 2);

        system.ClosePolls();

        // Test voting after close
        Console.WriteLine("\nAttempting to vote after polls close:");
        system.CastVote("V999", 1);

        system.PrintResults();
        system.PrintAuditLog();
    }
}
