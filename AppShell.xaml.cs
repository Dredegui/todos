namespace FocusPlanner;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(TimerPage), typeof(TimerPage));
    }
}
