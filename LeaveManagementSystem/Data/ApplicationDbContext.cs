using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data
{
    // if not using the orm instead inherit from DbContext - standard entity class
    // super class that reperesent the database - ApplicationDbContext
    // connect using azure data through local or docker - (localdb)\mssqllocaldb or localhost, 1400 and then specify the sql login username and password
    // docker pull mcr.microsoft.com/mssql/server
    // docker run -e 'ACCEPT_EULA=Y' -e 'SA_PASSWORD=password' -p 1400:1433 -d mcr.microsoft.com/mssql/server

    // update-database - creates db for first time if theres no current database
    // adding the migration manually width dotnet cli if starting from scratch instead of the above - dotnet ef migrations add MigrationName (InitialMigration) typically, then dotnet ef database update
    // add-migration AddingLeaveType
    // for mistakes - Remove-Migration
    // scaffolding is built into visual studio, with cli - dotnet aspnet-codegenerator
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // name of table in the db
        public DbSet<LeaveType> LeaveTypes { get; set; }
    }
}
