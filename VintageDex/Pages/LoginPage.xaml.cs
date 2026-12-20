namespace VintageDex.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void OnForgotTapped(object sender, TappedEventArgs e)
    {
        string email = await DisplayPromptAsync("Wachtwoord vergeten?", "Vul je e-mailadres in.",
            "Herstellink aanvragen", "Annuleren", keyboard: Keyboard.Email);

        if (!string.IsNullOrWhiteSpace(email))
            await DisplayAlertAsync("Wachtwoord herstellen", "Als je adres bekend is, ontvang je een link die één uur geldig is.", "OK");
    }

    private async void OnRegisterTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync($"../{nameof(RegisterPage)}");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//Main/SetsPage");
    }
}
