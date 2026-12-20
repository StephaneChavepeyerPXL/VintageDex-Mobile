namespace VintageDex.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Voorkeuren", "Je wijzigingen gelden voor deze sessie.", "OK");
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WelcomePage");
    }
}
