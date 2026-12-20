using VintageDex.Models;
using System.Collections.ObjectModel;

namespace VintageDex.Pages;

[QueryProperty(nameof(Card), "Card")]
public partial class CardDetailPage : ContentPage
{
    public CardDetailPage()
    {
        InitializeComponent();
    }

    private ObservableCollection<CardCopy> copies = new();

    public Card Card
    {
        set
        {
            BindingContext = value;
            Title = value.Title;
            copies = value.Copies;
            BindableLayout.SetItemsSource(Copies, copies);
            for (int i = copies.Count; i < value.Count; i++)
            {
                copies.Add(new CardCopy { Condition = i == 0 ? "NM" : "GD", FirstEdition = i == 0 });
            }
            UpdateCount();
        }
    }

    private void UpdateCount()
    {
        CopyTitle.Text = $"Mijn exemplaren ({copies.Count})";
        ((Card)BindingContext).Count = copies.Count;
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        copies.Add(new CardCopy());
        UpdateCount();
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is CardCopy copy)
        {
            copies.Remove(copy);
            UpdateCount();
        }
    }
}
