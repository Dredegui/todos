# Todos

A Windows-first planner and activity tracker built with .NET MAUI and C#.

## Project idea

Todos is planned around two connected features:

- **Activity timer:** track time spent on categories such as study, workout, and work.
- **Progress calendar:** summarize the time recorded for each day and reward progress with collectible figurines. Studying more can unlock cooler figurines.

The first version is intentionally small. It has a home page and a timer page placeholder, with navigation between them. Timer controls, activity categories, local saving, the calendar, and figurine rewards are planned features and are not implemented yet.

## Tech and platforms

- .NET MAUI and C#
- Windows as the initial app target
- Android as a future target, with shared app code where practical
- Visual Studio Community with the .NET MAUI workload

## Open the starter

1. Install the .NET 10 SDK and .NET MAUI workload in Visual Studio Installer.
2. Open `FocusPlanner.sln` in Visual Studio Community.
3. Select the Windows Machine target and run the app.

The timer page currently displays a static `00:00:00` placeholder. The next development step is to implement timer behavior and session tracking.
