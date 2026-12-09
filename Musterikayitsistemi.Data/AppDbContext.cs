using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace Musterikayitsistemi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}