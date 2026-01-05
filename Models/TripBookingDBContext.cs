using Microsoft.EntityFrameworkCore;

namespace TripBookingSystem;

public class TripBookingDBContext : DbContext
{
    public TripBookingDBContext(DbContextOptions<TripBookingDBContext> options)
       : base(options)
    {
    }
    public virtual DbSet<CategoryModel> TbCategories { get; set; }
    public virtual DbSet<CountryModel> TbCountries { get; set; }
    public virtual DbSet<CityModel> TbCities { get; set; }
    public virtual DbSet<ImageModel> TbImages { get; set; }
    public virtual DbSet<TripModel> TbTrips { get; set; }
    public virtual DbSet<BookingModel> TbBookings { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {

        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CityModel>(entity =>
        {
            entity.HasOne(c => c.TbCountry).WithMany(c => c.TbCities).HasForeignKey(a => a.CountryId);
        });

        modelBuilder.Entity<TripModel>(entity =>
        {
            entity.HasOne(c => c.TbCategories).WithMany(c => c.TbTrips).HasForeignKey(a => a.CategoryId);
            entity.HasOne(c => c.TbCities).WithMany(c => c.TbTrips).HasForeignKey(a => a.CityId);
        });
        modelBuilder.Entity<ImageModel>(entity =>
        {
            entity.HasOne(i=>i.TbTrip).WithMany(i=>i.TbImage).HasForeignKey(a=>a.TripId);
        });


        modelBuilder.Entity<BookingModel>(entity =>
        {
            entity.HasOne(b => b.TbTrips).WithMany(t => t.TbBooking).HasForeignKey(a => a.TripId);
        });
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<string>().HaveMaxLength(200);
        configurationBuilder.Properties<decimal>().HaveColumnType("decimal(8,2)");
        configurationBuilder.Properties<DateTime>().HaveColumnType("DateTime");
    }
}
