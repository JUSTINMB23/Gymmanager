namespace Gymmanager;

public class Gym
{
    private readonly List<Member> _members = new();
    private int _nextId = 1;

    public string Name { get; }
    public IReadOnlyList<Member> Members => _members;

    public Gym(string name) => Name = name;

    public Member Register(string name, string phone, MembershipPlan plan)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");

        var member = new Member(_nextId++, name.Trim(), phone.Trim(), plan);
        _members.Add(member);
        return member;
    }

    public Member? FindById(int id) => _members.FirstOrDefault(m => m.Id == id);

    public Member Get(int id) =>
        FindById(id) ?? throw new KeyNotFoundException($"No member with ID {id}.");

    public List<Member> Search(string text) =>
        _members.Where(m => m.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();

    public bool Remove(int id)
    {
        var member = FindById(id);
        return member != null && _members.Remove(member);
    }

    public List<Member> ExpiringWithin(int days) =>
        _members.Where(m => m.IsActive && m.DaysLeft <= days)
            .OrderBy(m => m.DaysLeft)
            .ToList();

    public decimal RevenueForMonth(int year, int month) =>
        _members.SelectMany(m => m.Payments)
            .Where(p => p.Date.Year == year && p.Date.Month == month)
            .Sum(p => p.Amount);

    public int CheckInsToday() =>
        _members.SelectMany(m => m.CheckIns)
            .Count(c => c.Time.Date == DateTime.Today);
    internal Member AddExisting(int id, string name, string phone, MembershipPlan plan)
    {
        var member = new Member(id, name, phone, plan);
        _members.Add(member);
        _nextId = Math.Max(_nextId, id + 1);
        return member;
    }
}