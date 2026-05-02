using Microsoft.EntityFrameworkCore;

namespace Bus_Management_System.Models
{
    public class DBConnection : DbContext
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Route>()
                .HasOne(r => r.SourceCity)
                .WithMany(c => c.SourceRoutes)
                .HasForeignKey(r => r.SourceCityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Route>()
                .HasOne(r => r.DestinationCity)
                .WithMany(c => c.DestinationRoutes)
                .HasForeignKey(r => r.DestinationCityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookingSeat>()
    .HasOne(bs => bs.Booking)
    .WithMany(b => b.BookingSeat)
    .HasForeignKey(bs => bs.BookingId)
    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<BookingSeat>()
                .HasOne(bs => bs.Seat)
                .WithMany(s => s.BookingSeat)
                .HasForeignKey(bs => bs.SeatId)
                .OnDelete(DeleteBehavior.NoAction);

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           
          optionsBuilder.UseSqlServer(@"Server=LAPTOP-RUGGBMTE\MSSQLSERVER01;Database=Busdb;Trusted_Connection=True;TrustServerCertificate=True;");
        }


        public DbSet<City> Cities { get; set; }

        public DbSet<Terminal> Terminals  { get; set; }

       public DbSet<BoardingPoint> BoardingPoints  { get; set; }

       public DbSet<BusCompany> BusCompanies  { get; set; }

        public DbSet<Trip> Trips  { get; set; }

        public DbSet<TripBoardingPoint> TripBoardingPoints  { get; set; }

        public DbSet<BookingSeat> BookingSeats { get; set; }
        public DbSet<Seat> Seats  { get; set; }
       public DbSet<Admin> Admins { get; set; }


        public DbSet<Bus> Buses  { get; set; }

         public DbSet<Route> Routes   { get; set; }

          public DbSet<Driver> Drivers   { get; set; }
          public DbSet<User>  Users  { get; set; }
        
         public DbSet<Booking> Bookings  { get; set; }

        
         public DbSet<Payment> Payments   { get; set; }

         public DbSet<Cancellation> Cancellations   { get; set; }

        public DbSet<IpOtpLog> IpOtpLogs { get; set; }

        public DbSet<TripSeat> TripSeats { get; set; }

        public DbSet<PendingBooking> PendingBookings { get; set; }

        public DbSet<PandingBookingSeat> pendingBookingSeats {  get; set; }

    }
}
