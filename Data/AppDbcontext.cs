
﻿using Microsoft.EntityFrameworkCore;
using MyApi.Models;                         
namespace MyFirstMVCApp.Models
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
    }
}