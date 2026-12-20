using VintageDex.Models;
using VintageDex.Data;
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
            ShowWish(value);
            copies = value.Copies;
            BindableLayout.SetItemsSource(Copies, copies);
            for (int i = copies.Count; i < value.Count; i++)
            {
                copies.Add(new CardCopy { Condition = i == 0 ? "NM" : "GD", FirstEdition = i == 0 });
            }
            UpdateCount();
        }
    }

    private void ShowWish(Card card)
    {
        WishButton.Text = DemoCards.Wishlist.Any(c => c.Image == card.Image)
            ? "♥  Van verlanglijst halen" : "♡  Op verlanglijst";
    }

    private void OnWishClicked(object sender, EventArgs e)
    {
        var card = (Card)BindingContext;
        if (DemoCards.Wishlist.RemoveAll(c => c.Image == card.Image) == 0)
            DemoCards.Wishlist.Add(card);

        ShowWish(card);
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
