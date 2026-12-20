namespace VintageDex.Models;

public class Card
{
    public string Name { get; set; } = "";
    public string SetName { get; set; } = "";
    public string Image { get; set; } = "";
    public int Number { get; set; }
    public int Count { get; set; }
    public System.Collections.ObjectModel.ObservableCollection<CardCopy> Copies { get; } = new();
    public bool IsMissing => Count == 0;
    public string Title => $"{Name} #{Number}";
    public string Quantity => $"In collectie: {Count}";
}
