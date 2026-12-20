using VintageDex.Models;
using VintageDex.ViewModels;

namespace VintageDex.Pages;

public partial class SetsPage : ContentPage
{
    public SetsPage()
    {
        InitializeComponent();
        BindingContext = new SetsViewModel();
    }

    private async void OnSetSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is CardSet set)
        {
            ((CollectionView)sender).SelectedItem = null;
            await Shell.Current.GoToAsync(nameof(CardsPage),
                new Dictionary<string, object> { { "Set", set } });
        }
    }
}
