using AiTeacherService.Models;
using Microsoft.EntityFrameworkCore;

namespace AiTeacherService.Data;

public class AiDbContext : DbContext
{
    public AiDbContext(DbContextOptions<AiDbContext> options) : base(options)
    {
    }

    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
}
