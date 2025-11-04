using Microsoft.EntityFrameworkCore;
using UnityARNavigatorAPI.Models;

namespace UnityARNavigatorAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Node> Nodes { get; set; }
        public DbSet<Edge> Edges { get; set; }
    }
}
