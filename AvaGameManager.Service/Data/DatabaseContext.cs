using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using AvaGameManager.Service.Entities;
using System;

namespace AvaGameManager.Service.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<GameEntity> Games { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=games.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GameEntity>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Path).IsRequired().HasMaxLength(500);
                entity.Property(e => e.IconPath).HasMaxLength(500);
                entity.Property(e => e.SavePath).HasMaxLength(500);  // 存档路径最大长度
                entity.Property(e => e.BackupPath).HasMaxLength(500);  // 备份路径最大长度
                entity.Property(e => e.SaveShortcut).HasMaxLength(50);
                entity.Property(e => e.LoadShortcut).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            });
        }

        public void EnsureDatabaseCreated()
        {
            try
            {
                Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                // 如果EnsureCreated失败，尝试手动创建
                Console.WriteLine($"EnsureCreated failed: {ex.Message}, trying manual creation...");
                CreateDatabaseManually();
            }
        }

        private void CreateDatabaseManually()
        {
            try
            {
                using var connection = new SqliteConnection("Data Source=games.db");
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Games (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Path TEXT NOT NULL,
                        IconPath TEXT,
                        SavePath TEXT,
                        BackupPath TEXT,
                        SaveShortcut TEXT,
                        LoadShortcut TEXT,
                        CreatedAt TEXT DEFAULT CURRENT_TIMESTAMP,
                        UpdatedAt TEXT DEFAULT CURRENT_TIMESTAMP
                    )";
                command.ExecuteNonQuery();
                Console.WriteLine("Database and table created successfully.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create database: {ex.Message}", ex);
            }
        }
    }
}