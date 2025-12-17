using Microsoft.EntityFrameworkCore;
using XmlIsValid_CORE.Domain.Entities;

namespace XmlIsValid_INFRA.ContextDbs
{
    public class Context : DbContext
    {

        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<ValidationLog> ValidationLogs { get; set; }
         public DbSet<XmlSchemaDefinition> XmlSchemaDefinitions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().HasKey(u => u.Id);
            modelBuilder.Entity<Subscription>().HasKey(s => s.Id);
            modelBuilder.Entity<ValidationLog>().HasKey(v => v.Id);
        }
    }
}
