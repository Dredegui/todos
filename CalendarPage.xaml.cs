namespace FocusPlanner;

public partial class CalendarPage : ContentPage
{
    FocusSessionDatabase database;
    public CalendarPage(FocusSessionDatabase focusSessionDatabase)
	{
		InitializeComponent();
		database = focusSessionDatabase;
		// Get daily, monthly and most recent totals
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadStatsAsync();
    }

    public async Task LoadStatsAsync()
	{
        TimeSpan mtotal = await GetMonthlySessions();
		TimeSpan dtotal = await GetDailySessions();
        FocusSession latestSession= await database.GetLatestSession();

		dailyTotal.Text = formatTimeSpan(dtotal);
		monthlyTotal.Text = formatTimeSpan(mtotal); 
		if (latestSession != null)
		{
			latestTotal.Text = formatTimeSpan(latestSession.Duration);
		}
	}


    public async Task<TimeSpan> GetMonthlySessions()
	{
		List<FocusSession> allSessions = await database.GetSessionsAsync();
		TimeSpan totalHours = new (0);
		DateTime now = DateTime.Now;
		for (int i = 0; i < allSessions.Count; i++)
		{
			if (allSessions[i].StartTime.Month == now.Month)
			{
				totalHours += allSessions[i].Duration;
			}
		}
		return totalHours;
	}

	public async Task<TimeSpan> GetDailySessions()
	{
		List<FocusSession> allSessions = await database.GetSessionsAsync();
		TimeSpan totalHours = new (0);
		DateTime now = DateTime.Now;
		for (int i = 0; i < allSessions.Count; i++)
		{
            if (allSessions[i].StartTime.Day == now.Day)
            {
                totalHours += allSessions[i].Duration;
            }
        }
		return totalHours;
	}

	public string formatTimeSpan(TimeSpan time)
	{
		return time.Hours + "h " + time.Minutes + "m";
	}


}