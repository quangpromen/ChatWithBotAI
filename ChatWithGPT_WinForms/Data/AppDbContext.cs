using ChatWithGPT_WinForms.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatWithGPT_WinForms.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ChatSession> Sessions => Set<ChatSession>();
        public DbSet<ChatMessage> Messages => Set<ChatMessage>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sử dụng SQL Server Authentication
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=ChatGPTApp;User Id=sa;Password=***;Encrypt=True;TrustServerCertificate=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChatSession>().ToTable("ChatSessions");
            modelBuilder.Entity<ChatMessage>().ToTable("ChatMessages");

            modelBuilder.Entity<ChatSession>()
                .Property(p => p.Title).HasMaxLength(200).IsRequired();

            modelBuilder.Entity<ChatMessage>()
                .HasOne(m => m.Session)
                .WithMany(s => s.Messages!)
                .HasForeignKey(m => m.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
