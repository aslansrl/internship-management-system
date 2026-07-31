using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TaskBoard.Web.Data;

public class TaskBoardDbContextFactory
    : IDesignTimeDbContextFactory<TaskBoardDbContext>
{
    public TaskBoardDbContext CreateDbContext(string[] args)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        string connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection bağlantı dizesi appsettings.json içinde bulunamadı.");

        var optionsBuilder = new DbContextOptionsBuilder<TaskBoardDbContext>();
        optionsBuilder.UseSqlite(connectionString);

        return new TaskBoardDbContext(optionsBuilder.Options);
    }
}
