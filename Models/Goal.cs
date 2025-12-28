namespace MoneyTreesApi.Models;

public class Goal
{
    private Guid Id { get; set; }
    private decimal GoalAmount;
    private DateOnly DateCreated;
    private DateOnly? GoalDate;
    public decimal AmountSaved { get; set; }
}