using VintageDex.Models;
using VintageDex.ViewModels;
using VintageDex.Data;

namespace VintageDex.Pages;

[QueryProperty(nameof(Friend), "Friend")]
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

    public string Friend { get; set; } = "";

    public CardSet Set
    {
        set
        {
            Title = $"{value.Name} ({value.ReleaseYear})";
            viewModel.LoadCards(value.Name);
            ShowCards();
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

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Friend != "")
        {
            string setName = viewModel.Cards.First().SetName;
            Title = $"Collectie van {Friend} · {setName}";
            CardList.SelectionMode = SelectionMode.None;
            int offset = Friend == "Ash" ? 0 : Friend == "Misty" ? 1 : 2;
            viewModel.Cards = DemoCards.GetCards().Where(c => c.SetName == setName).ToList();
            foreach (var card in viewModel.Cards)
                card.Count = (card.Number + offset) % 3 == 0 ? 0 : 1;
        }
        ShowCards();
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
