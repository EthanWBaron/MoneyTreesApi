namespace MoneyTreesApi.Models;

public class User
{
    private Guid Id { get; set; }
    public required string Username { get; set; }
    public List<Goal>? Goals { get; set; }
    public int CompletedGoals { get; set; }
}