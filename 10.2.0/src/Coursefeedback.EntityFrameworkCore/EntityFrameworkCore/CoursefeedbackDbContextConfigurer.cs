using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Coursefeedback.EntityFrameworkCore;

public static class CoursefeedbackDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<CoursefeedbackDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<CoursefeedbackDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
