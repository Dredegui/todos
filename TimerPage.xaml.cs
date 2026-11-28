using System.Diagnostics;

namespace FocusPlanner;

public partial class TimerPage : ContentPage
{
    private readonly Stopwatch stopwatch = new Stopwatch();
    private DateTime startTime = DateTime.MinValue;
    private readonly IDispatcherTimer _displayTimer;

    FocusSessionDatabase database;

    public TimerPage(FocusSessionDatabase focusSessionDatabase)
    {
        InitializeComponent();
        _displayTimer = Dispatcher.CreateTimer();
        _displayTimer.Interval = TimeSpan.FromSeconds(1);
        _displayTimer.Tick += (_, _) => UpdateDisplay();
        database = focusSessionDatabase;
    }

    private void StartTimer(object sender, EventArgs e)
    {
        if (startTime == DateTime.MinValue)
        {
                startTime = DateTime.Now;
        }
        stopwatch.Start();
        _displayTimer.Start();
        TimeLabel.Style = (Style)Application.Current.Resources["BaseLabelStyle"];
        UpdateDisplay();
    }

    private void StopTimer(object sender, EventArgs e)
    {
        stopwatch.Stop();
        _displayTimer.Stop();
        TimeLabel.Style = (Style)Application.Current.Resources["MutedLabelStyle"];
        UpdateDisplay();
    }

    private async void FinishTimer(object sender, EventArgs e)
    {
        if (_displayTimer.IsRunning) {
            var newSession = new FocusSession {
                StartTime = startTime,
                Duration = stopwatch.Elapsed
            };
            await database.SaveSessionAsync(newSession);
        }
        startTime = DateTime.MinValue;
        stopwatch.Reset();
        _displayTimer.Stop();
        TimeLabel.Style = (Style)Application.Current.Resources["MutedLabelStyle"];
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        TimeSpan elapsed = stopwatch.Elapsed;

        TimeLabel.Text =
            $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
    }
}
