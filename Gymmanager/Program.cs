using Gymmanager;

var gym = new Gym("FitZone");
var justin = gym.Register("Justin Mbiza", "500111222", new StudentPlan());
var anna = gym.Register("Anna Kowalska", "500100200", new PremiumPlan());
gym.Register("Piotr Nowak", "600300400", new BasicPlan());

justin.Pay(1);
anna.Pay(3);
justin.RecordCheckIn();

Console.WriteLine("All members:");
foreach (var m in gym.Members)
    Console.WriteLine($"  {m} | active: {m.IsActive}");

Console.WriteLine("\nSearch 'ann':");
foreach (var m in gym.Search("ann"))
    Console.WriteLine($"  {m}");

Console.WriteLine("\nExpiring within 40 days:");
foreach (var m in gym.ExpiringWithin(40))
    Console.WriteLine($"  {m.Name}: {m.DaysLeft} days left");

Console.WriteLine($"\nRevenue this month: {gym.RevenueForMonth(DateTime.Today.Year, DateTime.Today.Month)} PLN");
Console.WriteLine($"Check-ins today: {gym.CheckInsToday()}");

gym.Remove(3);
Console.WriteLine($"\nMembers after removing ID 3: {gym.Members.Count}");