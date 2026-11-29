using Microsoft.EntityFrameworkCore;
using streaming_app_Gestion.Categories.Model;
using streaming_app_Gestion.ErrorHandler.Model;
using streaming_app_Gestion.Images.Model;
using streaming_app_Gestion.Movies.Model;
using streaming_app_Gestion.Reviews.Model;
using streaming_app_Gestion.Series.Model;
using streaming_app_Gestion.Statuses.Model;

namespace streaming_app_Gestion
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Error> Errors { get; set; }
        //public DbSet<Image> Images { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Serie> Series { get; set; }
        public DbSet<Status> Statuses { get; set; }

        // Image is not mapped as a DbSet: its entity carries an IFormFile (upload payload),
        // which EF Core cannot persist. Store only the resolved firebaseUrl if it ever needs a table.
        //public DbSet<Image> Images { get; set; }

        //public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Movie -> Status y Movie -> Category -> Status forman dos caminos de cascada hacia Movie;
            // SQL Server los rechaza, así que las FKs hacia Status usan Restrict.
            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Status).WithMany()
                .HasForeignKey(m => m.statusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Category>()
                .HasOne(c => c.Status).WithMany()
                .HasForeignKey(c => c.statusId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
