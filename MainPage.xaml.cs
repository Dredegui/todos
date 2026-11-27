using System.Diagnostics;

namespace FocusPlanner;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private async void OnOpenTimerClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("///timer");
    }
}
