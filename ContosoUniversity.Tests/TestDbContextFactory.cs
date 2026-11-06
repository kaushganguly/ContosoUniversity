using System;
using ContosoUniversity.Data;
using Microsoft.EntityFrameworkCore;

namespace ContosoUniversity.Tests;

/// <summary>
/// Creates an isolated, uniquely-named in-memory SchoolContext for each test,
/// avoiding the need for a real SQL Server instance.
/// </summary>
public static class TestDbContextFactory
{
    public static SchoolContext Create()
    {
        var options = new DbContextOptionsBuilder<SchoolContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new SchoolContext(options);
    }
}
