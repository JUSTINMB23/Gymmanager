namespace Gymmanager;

public abstract class MembershipPlan
{
    public abstract string Name { get; }
    public abstract decimal MonthlyPrice { get; }
    public virtual bool IncludesClasses => false;

    public override string ToString() =>
        $"{Name} - {MonthlyPrice} PLN/month, classes: {(IncludesClasses ? "yes" : "no")}";

    public static MembershipPlan FromName(string name) => name.ToLower() switch
    {
        "basic" => new BasicPlan(),
        "premium" => new PremiumPlan(),
        "student" => new StudentPlan(),
        _ => throw new ArgumentException($"Unknown plan: {name}")
    };
}

public class BasicPlan : MembershipPlan
{
    public override string Name => "Basic";
    public override decimal MonthlyPrice => 99m;
}

public class PremiumPlan : MembershipPlan
{
    public override string Name => "Premium";
    public override decimal MonthlyPrice => 179m;
    public override bool IncludesClasses => true;
}

public class StudentPlan : MembershipPlan
{
    public override string Name => "Student";
    public override decimal MonthlyPrice => 69m;
}