using System.Text.Json;

namespace Gymmanager;

public interface IGymStorage
{
    void Save(Gym gym);
    Gym? Load();
}

internal record MemberData(int Id, string Name, string Phone, string Plan,
    DateTime PaidUntil, List<Payment> Payments, List<CheckIn> CheckIns);

internal record GymData(string Name, List<MemberData> Members);

public class JsonGymStorage : IGymStorage
{
    private readonly string _path;

    public JsonGymStorage(string path) => _path = path;

    public void Save(Gym gym)
    {
        var data = new GymData(gym.Name, gym.Members.Select(m => new MemberData(
            m.Id, m.Name, m.Phone, m.Plan.Name, m.PaidUntil,
            m.Payments.ToList(), m.CheckIns.ToList())).ToList());

        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_path, json);
    }

    public Gym? Load()
    {
        if (!File.Exists(_path)) return null;

        var data = JsonSerializer.Deserialize<GymData>(File.ReadAllText(_path));
        if (data == null) return null;

        var gym = new Gym(data.Name);
        foreach (var d in data.Members)
        {
            var member = gym.AddExisting(d.Id, d.Name, d.Phone, MembershipPlan.FromName(d.Plan));
            member.Restore(d.PaidUntil, d.Payments, d.CheckIns);
        }
        return gym;
    }
}