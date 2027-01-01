using Core.Entities.Concrete;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class OtoKiralamaContext : DbContext
    {
        public OtoKiralamaContext(DbContextOptions<OtoKiralamaContext> options) : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Color> Colors { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<RentalExtra> RentalExtras { get; set; }
        public DbSet<Office> Offices { get; set; }
        public DbSet<Extra> Extras { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<CarImage> CarImages { get; set; }
        public DbSet<OperationClaim> OperationClaims { get; set; }
        public DbSet<UserOperationClaim> UserOperationClaims { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brand>().Property(b => b.BrandName).IsRequired().HasMaxLength(50);
            modelBuilder.Entity<Color>().Property(c => c.ColorName).IsRequired().HasMaxLength(50);

            modelBuilder.Entity<Car>(car =>
            {
                car.Property(c => c.Descriptions).IsRequired().HasMaxLength(100);
                car.Property(c => c.ModelName).IsRequired().HasMaxLength(50);
                car.Property(c => c.Segment).IsRequired().HasMaxLength(20);
                car.Property(c => c.Transmission).IsRequired().HasMaxLength(20);
                car.Property(c => c.FuelType).IsRequired().HasMaxLength(20);
                car.Property(c => c.DailyPrice).HasPrecision(18, 2);
                car.Property(c => c.Deposit).HasPrecision(18, 2);
                car.HasOne<Brand>().WithMany().HasForeignKey(c => c.BrandId).OnDelete(DeleteBehavior.Restrict);
                car.HasOne<Color>().WithMany().HasForeignKey(c => c.ColorId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<CarImage>(image =>
            {
                image.Property(i => i.ImagePath).IsRequired().HasMaxLength(260);
                image.HasOne<Car>().WithMany().HasForeignKey(i => i.CarId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<User>(user =>
            {
                user.Property(u => u.FirstName).IsRequired().HasMaxLength(50);
                user.Property(u => u.LastName).IsRequired().HasMaxLength(50);
                user.Property(u => u.Email).IsRequired().HasMaxLength(256);
                user.Property(u => u.PasswordHash).IsRequired().HasMaxLength(64);
                user.Property(u => u.PasswordSalt).IsRequired().HasMaxLength(128);
                user.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Customer>(customer =>
            {
                customer.Property(c => c.CompanyName).HasMaxLength(100);
                customer.HasIndex(c => c.UserId).IsUnique();
                customer.HasOne<User>().WithOne().HasForeignKey<Customer>(c => c.UserId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Rental>(rental =>
            {
                rental.Property(r => r.Code).HasMaxLength(20);
                rental.HasIndex(r => r.Code).IsUnique();
                rental.Property(r => r.Status).IsRequired().HasMaxLength(20);
                rental.Property(r => r.TotalPrice).HasPrecision(18, 2);
                rental.Property(r => r.DriverName).HasMaxLength(100);
                rental.Property(r => r.DriverPhone).HasMaxLength(20);
                rental.HasOne<Office>().WithMany().HasForeignKey(r => r.PickupOfficeId).OnDelete(DeleteBehavior.Restrict);
                rental.HasOne<Office>().WithMany().HasForeignKey(r => r.ReturnOfficeId).OnDelete(DeleteBehavior.Restrict);
                rental.HasOne<Car>().WithMany().HasForeignKey(r => r.CarId).OnDelete(DeleteBehavior.Restrict);
                rental.HasOne<Customer>().WithMany().HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RentalExtra>(extra =>
            {
                extra.Property(e => e.Name).IsRequired().HasMaxLength(50);
                extra.Property(e => e.TotalPrice).HasPrecision(18, 2);
                extra.HasOne<Rental>().WithMany().HasForeignKey(e => e.RentalId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Office>(office =>
            {
                office.Property(o => o.Name).IsRequired().HasMaxLength(100);
                office.Property(o => o.City).IsRequired().HasMaxLength(50);
                office.Property(o => o.Address).IsRequired().HasMaxLength(250);
                office.Property(o => o.Phone).HasMaxLength(20);
                office.Property(o => o.WorkingHours).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Extra>(extra =>
            {
                extra.Property(e => e.Name).IsRequired().HasMaxLength(50);
                extra.Property(e => e.Description).HasMaxLength(200);
                extra.Property(e => e.Price).HasPrecision(18, 2);
            });

            modelBuilder.Entity<ContactMessage>(message =>
            {
                message.Property(m => m.Name).IsRequired().HasMaxLength(100);
                message.Property(m => m.Email).IsRequired().HasMaxLength(256);
                message.Property(m => m.Message).IsRequired().HasMaxLength(2000);
            });

            modelBuilder.Entity<OperationClaim>(claim =>
            {
                claim.Property(c => c.Name).IsRequired().HasMaxLength(100);
                claim.HasIndex(c => c.Name).IsUnique();
            });

            modelBuilder.Entity<UserOperationClaim>(claim =>
            {
                claim.HasIndex(c => new { c.UserId, c.OperationClaimId }).IsUnique();
                claim.HasOne<User>().WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
                claim.HasOne<OperationClaim>().WithMany().HasForeignKey(c => c.OperationClaimId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
