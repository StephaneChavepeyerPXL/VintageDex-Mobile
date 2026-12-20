namespace VintageDex.Models;

public class Comparison
{
    public CardSet Set { get; set; } = new();
    public int FriendCount { get; set; }
    public string FriendTotal => $"{FriendCount} / {Set.TotalCards}";
    public double FriendProgress => (double)FriendCount / Set.TotalCards;
}
