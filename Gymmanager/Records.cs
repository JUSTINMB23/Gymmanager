namespace Gymmanager;

public record Payment(DateTime Date, decimal Amount, int Months);

public record CheckIn(DateTime Time);