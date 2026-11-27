using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace FocusPlanner;

public class FocusSessionDatabase
{
    SQLiteAsyncConnection database;

    async public Task InitializeAsync()
    {
        if (database != null)
            return;
        database = new SQLiteAsyncConnection(DatabaseSettings.DatabasePath, DatabaseSettings.Flags);
        await database.CreateTableAsync<FocusSession>();
    }

    public async Task<List<FocusSession>> GetSessionsAsync()
    {
        await InitializeAsync();
        return await database.Table<FocusSession>().ToListAsync();
    }

    public async Task<List<FocusSession>> GetDaySessions(DateTime date)
    {
        await InitializeAsync();
        return await database.Table<FocusSession>().Where(s => s.StartTime.Date.Equals(date.Date)).ToListAsync();
    }

    public async Task<List<FocusSession>> GetTodaySessions()
    {
        await InitializeAsync();
        return await GetDaySessions(DateTime.Today);
    }
    
    public async Task<int> SaveSessionAsync(FocusSession session)
    {
        await InitializeAsync();
        if (session.Id != 0)
            return await database.UpdateAsync(session);
        else
            return await database.InsertAsync(session);
    }
    
    public async Task<int> DeleteSessionAsync(FocusSession session)
    {
        await InitializeAsync();
        return await database.DeleteAsync(session);
    }






}
