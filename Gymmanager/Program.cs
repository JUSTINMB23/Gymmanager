using Gymmanager;

var anna = new Member(1, "Anna Kowalska", "500100200", new PremiumPlan());
Console.WriteLine(anna);
Console.WriteLine($"Active: {anna.IsActive}");

var p = anna.Pay(2);
Console.WriteLine($"Paid {p.Amount} PLN. Paid until: {anna.PaidUntil:d}, days left: {anna.DaysLeft}");

anna.RecordCheckIn();
Console.WriteLine($"Check-ins: {anna.CheckIns.Count}");

anna.ChangePlan(MembershipPlan.FromName("student"));
Console.WriteLine(anna);