using Microsoft.EntityFrameworkCore;

namespace ChatAgent.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
