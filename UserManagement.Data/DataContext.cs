using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using UserManagement.Models;

namespace UserManagement.Data;

public class DataContext : DbContext, IDataContext
{
    public DataContext() => Database.EnsureCreated();


    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseInMemoryDatabase("UserManagement.Data.DataContext");
        options.EnableSensitiveDataLogging();
    }


    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>().HasData(new[]
        {
            new User { Id = 1, Forename = "Peter", Surname = "Loew", Email = "ploew@example.com", IsActive = true, DateOfBirth = new DateOnly(2001,01,01)},
            new User { Id = 2, Forename = "Benjamin Franklin", Surname = "Gates", Email = "bfgates@example.com", IsActive = true, DateOfBirth = new DateOnly(1999,12,12) },
            new User { Id = 3, Forename = "Castor", Surname = "Troy", Email = "ctroy@example.com", IsActive = false, DateOfBirth = new DateOnly(1980,04,30) },
            new User { Id = 4, Forename = "Memphis", Surname = "Raines", Email = "mraines@example.com", IsActive = true, DateOfBirth = new DateOnly(1980,06,17) },
            new User { Id = 5, Forename = "Stanley", Surname = "Goodspeed", Email = "sgodspeed@example.com", IsActive = true, DateOfBirth = new DateOnly(1993,10,06) },
            new User { Id = 6, Forename = "H.I.", Surname = "McDunnough", Email = "himcdunnough@example.com", IsActive = true, DateOfBirth = new DateOnly(2003,03,21) },
            new User { Id = 7, Forename = "Cameron", Surname = "Poe", Email = "cpoe@example.com", IsActive = false, DateOfBirth = new DateOnly(1979,09,18) },
            new User { Id = 8, Forename = "Edward", Surname = "Malus", Email = "emalus@example.com", IsActive = false, DateOfBirth = new DateOnly(1977,05,19) },
            new User { Id = 9, Forename = "Damon", Surname = "Macready", Email = "dmacready@example.com", IsActive = false, DateOfBirth = new DateOnly(1985,08,09) },
            new User { Id = 10, Forename = "Johnny", Surname = "Blaze", Email = "jblaze@example.com", IsActive = true, DateOfBirth = new DateOnly(1997,08,03) },
            new User { Id = 11, Forename = "Robin", Surname = "Feld", Email = "rfeld@example.com", IsActive = true, DateOfBirth = new DateOnly(1991,04,11) },
        });

        model.Entity<Log>().HasData(new[]
        {
            new Log { Id = 1, UserId = 1, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 2, UserId = 2, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 3, UserId = 3, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 4, UserId = 4, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 5, UserId = 5, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 6, UserId = 6, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 7, UserId = 7, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 8, UserId = 8, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 9, UserId = 9, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 10, UserId = 10, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now},
            new Log { Id = 11, UserId = 11, Action = "Created", EventInformation = "User Created", TimeStamp = DateTime.Now}
        });
    }



    public DbSet<User>? Users { get; set; }
    public DbSet<Log>? Logs { get; set; }

    public IQueryable<TEntity> GetAll<TEntity>() where TEntity : class
        => base.Set<TEntity>();

    public void Create<TEntity>(TEntity entity) where TEntity : class
    {
        base.Add(entity);
        SaveChanges();
    }

    public new void Update<TEntity>(TEntity entity) where TEntity : class
    {
        base.Update(entity);
        SaveChanges();
    }

    public void Delete<TEntity>(TEntity entity) where TEntity : class
    {
        base.Remove(entity);
        SaveChanges();
    }
}
