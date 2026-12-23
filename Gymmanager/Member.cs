namespace Gymmanager;

public class Member : Person
{
    private readonly List<Payment> _payments = new();
    private readonly List<CheckIn> _checkIns = new();

    public MembershipPlan Plan { get; private set; }
    public DateTime PaidUntil { get; private set; }

    public IReadOnlyList<Payment> Payments => _payments;
    public IReadOnlyList<CheckIn> CheckIns => _checkIns;

    public Member(int id, string name, string phone, MembershipPlan plan)
        : base(id, name, phone)
    {
        Plan = plan;
        PaidUntil = DateTime.Today.AddDays(-1); // not active until first payment
    }

    public bool IsActive => PaidUntil >= DateTime.Today;
    public int DaysLeft => Math.Max(0, (PaidUntil - DateTime.Today).Days);

    public override string GetRole() => $"{Plan.Name} member";

    public void ChangePlan(MembershipPlan newPlan) => Plan = newPlan;

    public Payment Pay(int months)
    {
        if (months <= 0) throw new ArgumentException("Months must be at least 1.");

        decimal amount = Plan.MonthlyPrice * months;
        DateTime start = IsActive ? PaidUntil : DateTime.Today;
        PaidUntil = start.AddMonths(months);

        var payment = new Payment(DateTime.Now, amount, months);
        _payments.Add(payment);
        return payment;
    }

    public CheckIn RecordCheckIn()
    {
        if (!IsActive)
            throw new InvalidOperationException($"{Name}'s membership has expired.");

        var checkIn = new CheckIn(DateTime.Now);
        _checkIns.Add(checkIn);
        return checkIn;
    }
internal void Restore(DateTime paidUntil, IEnumerable<Payment> payments, IEnumerable<CheckIn> checkIns)
{
    PaidUntil = paidUntil;
    _payments.AddRange(payments);
    _checkIns.AddRange(checkIns);
}
}