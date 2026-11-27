using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace FocusPlanner;

public class FocusSession
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public TimeSpan Duration { get; set; }
    public string Category { get; set; } = "Study";
}
