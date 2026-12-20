using VintageDex.Data;
using VintageDex.Models;

namespace VintageDex.ViewModels;

public class CardsViewModel
{
    public List<Card> Cards { get; set; } = new();

    public void LoadCards(string setName)
    {
        Cards = DemoCards.All.Where(c => c.SetName == setName).ToList();
    }

    public List<Card> Filter(string search, string filter, int sort)
    {
        var result = Cards.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                                   || c.Number.ToString() == search);

        if (filter == "In bezit")
            result = result.Where(c => !c.IsMissing);
        else if (filter == "Ontbrekend")
            result = result.Where(c => c.IsMissing);

        if (sort == 1)
            return result.OrderBy(c => c.Name).ToList();

        return result.OrderBy(c => c.Number).ToList();
    }
}
