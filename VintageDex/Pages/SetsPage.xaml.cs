using VintageDex.ViewModels;

namespace VintageDex.Pages;

public partial class SetsPage : ContentPage
{
    public SetsPage()
    {
        InitializeComponent();
        BindingContext = new SetsViewModel();
    }
}