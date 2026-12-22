namespace Gymmanager;

public abstract class Person
{
    public int Id { get; }
    public string Name { get; set; }
    public string Phone { get; set; }

    protected Person(int id, string name, string phone)
    {
        Id = id;
        Name = name;
        Phone = phone;
    }

    public abstract string GetRole();

    public override string ToString() => $"[{Id}] {Name} ({GetRole()}), tel. {Phone}";
}