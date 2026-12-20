using VintageDex.Models;
using VintageDex.ViewModels;

namespace VintageDex.Pages;

[QueryProperty(nameof(Set), "Set")]
public partial class CardsPage : ContentPage
{
    public CardsPage()
    {
        InitializeComponent();
        BindingContext = viewModel;
        selectedFilter = AllButton;
        Sort.SelectedIndex = 0;
        CardSearch.TextChanged += (sender, e) => ShowCards();
        Sort.SelectedIndexChanged += (sender, e) => ShowCards();
    }

    private readonly CardsViewModel viewModel = new();
    private Button selectedFilter;

    public CardSet Set
    {
        set
        {
            Title = $"{value.Name} ({value.ReleaseYear})";
            viewModel.LoadCards(value.Name);
            ShowCards();
        }
    }

    private void ShowCards()
    {
        CardList.ItemsSource = viewModel.Filter(CardSearch.Text ?? "", selectedFilter.Text, Sort.SelectedIndex);
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        selectedFilter.BackgroundColor = Colors.Transparent;
        selectedFilter.TextColor = (Color)Application.Current!.Resources["Accent"];
        selectedFilter = (Button)sender;
        selectedFilter.BackgroundColor = (Color)Application.Current.Resources["Accent"];
        selectedFilter.TextColor = Colors.Black;
        ShowCards();
    }
}
