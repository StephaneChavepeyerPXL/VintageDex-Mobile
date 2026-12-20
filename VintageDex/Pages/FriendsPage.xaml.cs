using VintageDex.Models;
using VintageDex.ViewModels;

namespace VintageDex.Pages;

public partial class FriendsPage : ContentPage
{
    public FriendsPage()
    {
        InitializeComponent();
        Friend.SelectedIndex = 0;
    }

    private void OnFriendChanged(object sender, EventArgs e)
    {
        if (Friend.SelectedIndex < 0)
            return;

        int[][] counts = { new[] { 58, 42, 30, 65 }, new[] { 29, 48, 54, 15 }, new[] { 62, 23, 58, 38 } };
        FriendName.Text = Friend.SelectedItem.ToString();
        var sets = new SetsViewModel().CardSets;
        var comparisons = new List<Comparison>();

        for (int i = 0; i < sets.Count; i++)
        {
            comparisons.Add(new Comparison { Set = sets[i], FriendCount = counts[Friend.SelectedIndex][i] });
        }
        ComparisonList.ItemsSource = comparisons;
    }

    private async void OnSetSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Comparison row)
        {
            ComparisonList.SelectedItem = null;
            await Shell.Current.GoToAsync(nameof(CardsPage), new Dictionary<string, object>
            {
                { "Set", row.Set },
                { "Friend", FriendName.Text }
            });
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        string name = await DisplayPromptAsync("Vriend toevoegen", "Gebruikersnaam", "Toevoegen", "Annuleren");
        if (!string.IsNullOrWhiteSpace(name))
            await DisplayAlertAsync("Vriendschapsverzoek", $"Voorbeeldverzoek voor {name}", "OK");
    }
}
