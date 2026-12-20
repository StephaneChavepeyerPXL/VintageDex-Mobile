using VintageDex.Models;
using VintageDex.Data;

namespace VintageDex.Pages;

public partial class WishlistPage : ContentPage
{
    public WishlistPage()
    {
        InitializeComponent();
        Sort.SelectedIndex = 0;
        CardSearch.TextChanged += (sender, e) => ShowWishlist();
        Sort.SelectedIndexChanged += (sender, e) => ShowWishlist();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ShowWishlist();
    }

    private void ShowWishlist()
    {
        string search = CardSearch.Text ?? "";
        Wishes.ItemsSource = DemoCards.Wishlist
            .Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || c.Number.ToString() == search)
            .OrderBy(c => Sort.SelectedIndex == 0 ? c.SetName : c.Name).ToList();
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (((Button)sender).BindingContext is Card card)
        {
            DemoCards.Wishlist.Remove(card);
            ShowWishlist();
        }
    }

    private async void OnCardSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Card card)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Shell.Current.GoToAsync(nameof(CardDetailPage),
                new Dictionary<string, object> { { "Card", card } });
        }
    }
}
