using Gymmanager;

IGymStorage storage = new JsonGymStorage("gym-data.json");
var gym = storage.Load() ?? new Gym("FitZone");
if (gym.Members.Count == 0) SeedDemoData();

Console.WriteLine($"=== {gym.Name} Gym Manager ===");
Console.WriteLine("by Justin Mbiza (79050)");

bool running = true;
while (running)
{
    Console.WriteLine();
    Console.WriteLine("1. Register member");
    Console.WriteLine("2. List members");
    Console.WriteLine("3. Search member by name");
    Console.WriteLine("4. Change membership plan");
    Console.WriteLine("5. Record payment");
    Console.WriteLine("6. Record check-in");
    Console.WriteLine("7. Show expiring memberships");
    Console.WriteLine("8. Remove member");
    Console.WriteLine("9. Reports");
    Console.WriteLine("10. Save data");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");

    string choice = Console.ReadLine() ?? "";
    Console.WriteLine();

    try
    {
        switch (choice)
        {
            case "1": RegisterMember(); break;
            case "2": ListMembers(); break;
            case "3": SearchMembers(); break;
            case "4": ChangePlan(); break;
            case "5": RecordPayment(); break;
            case "6": RecordCheckIn(); break;
            case "7": ShowExpiring(); break;
            case "8": RemoveMember(); break;
            case "9": ShowReports(); break;
            case "10": storage.Save(gym); Console.WriteLine("Data saved."); break;
            case "0": storage.Save(gym); Console.WriteLine("Data saved."); running = false; break;
            default: Console.WriteLine("Unknown option, try again."); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

Console.WriteLine("Goodbye!");

// ---------- Menu actions ----------

void RegisterMember()
{
    string name = Ask("Full name: ");
    string phone = Ask("Phone: ");
    MembershipPlan plan = AskPlan();
    var member = gym.Register(name, phone, plan);
    Console.WriteLine($"Registered: {member}");
    Console.WriteLine("Tip: record a payment (option 5) to activate the membership.");
}

void ListMembers()
{
    if (gym.Members.Count == 0)
    {
        Console.WriteLine("No members yet.");
        return;
    }
    foreach (var m in gym.Members)
    {
        string status = m.IsActive ? $"ACTIVE until {m.PaidUntil:d}" : "EXPIRED";
        Console.WriteLine($"{m} | {status}");
    }
}

void SearchMembers()
{
    string text = Ask("Name contains: ");
    var results = gym.Search(text);
    if (results.Count == 0) Console.WriteLine("No matches.");
    foreach (var m in results) Console.WriteLine(m);
}

void ChangePlan()
{
    var member = gym.Get(AskInt("Member ID: "));
    Console.WriteLine($"Current plan: {member.Plan}");
    member.ChangePlan(AskPlan());
    Console.WriteLine($"Updated: {member}");
}

void RecordPayment()
{
    var member = gym.Get(AskInt("Member ID: "));
    int months = AskInt($"How many months? ({member.Plan.MonthlyPrice} PLN/month): ");
    var payment = member.Pay(months);
    Console.WriteLine($"Paid {payment.Amount} PLN. Active until {member.PaidUntil:d}.");
}

void RecordCheckIn()
{
    var member = gym.Get(AskInt("Member ID: "));
    member.RecordCheckIn();
    Console.WriteLine($"Welcome, {member.Name}! Days left: {member.DaysLeft}.");
    Console.WriteLine(member.Plan.IncludesClasses
        ? "Your plan includes group classes."
        : "Group classes are not included in your plan.");
}

void ShowExpiring()
{
    int days = AskInt("Show memberships ending within how many days? ");
    var list = gym.ExpiringWithin(days);
    if (list.Count == 0) Console.WriteLine("None.");
    foreach (var m in list) Console.WriteLine($"{m.Name}: {m.DaysLeft} days left");
}

void RemoveMember()
{
    var member = gym.Get(AskInt("Member ID: "));
    string confirm = Ask($"Remove {member.Name}? (y/n): ");
    if (confirm.ToLower() == "y" && gym.Remove(member.Id))
        Console.WriteLine("Member removed.");
    else
        Console.WriteLine("Cancelled.");
}

void ShowReports()
{
    var today = DateTime.Today;
    Console.WriteLine($"Revenue {today:MM/yyyy}: {gym.RevenueForMonth(today.Year, today.Month)} PLN");
    Console.WriteLine($"Check-ins today: {gym.CheckInsToday()}");
    Console.WriteLine($"Active members: {gym.Members.Count(m => m.IsActive)} / {gym.Members.Count}");
    Console.WriteLine("Members per plan:");
    foreach (var group in gym.Members.GroupBy(m => m.Plan.Name))
        Console.WriteLine($"  {group.Key}: {group.Count()}");
}

// ---------- Input helpers ----------

string Ask(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine() ?? "";
}

int AskInt(string prompt)
{
    while (true)
    {
        if (int.TryParse(Ask(prompt), out int value)) return value;
        Console.WriteLine("Please enter a whole number.");
    }
}

MembershipPlan AskPlan()
{
    Console.WriteLine("Plans: 1) Basic  2) Premium  3) Student");
    while (true)
    {
        switch (Ask("Choose plan: "))
        {
            case "1": return new BasicPlan();
            case "2": return new PremiumPlan();
            case "3": return new StudentPlan();
        }
        Console.WriteLine("Choose 1, 2 or 3.");
    }
}

void SeedDemoData()
{
    var justin = gym.Register("Justin Mbiza", "500111222", new StudentPlan());
    var anna = gym.Register("Anna Kowalska", "500100200", new PremiumPlan());
    gym.Register("Piotr Nowak", "600300400", new BasicPlan());
    justin.Pay(1);
    anna.Pay(3);
}
