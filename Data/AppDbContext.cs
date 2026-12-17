using Microsoft.EntityFrameworkCore;
using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        public DbSet<Student> Students => Set<Student>();

        public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();

        public DbSet<MastBillItem> MastBillItems => Set<MastBillItem>();
        public DbSet<MastOption> MastOptions => Set<MastOption>();
        public DbSet<StudentOrder> StudentOrders => Set<StudentOrder>();
        public DbSet<StudentOrderItem> StudentOrderItems => Set<StudentOrderItem>();
        public DbSet<StudentPayment> StudentPayments => Set<StudentPayment>();

        public DbSet<State> States => Set<State>();
        public DbSet<Course> Courses => Set<Course>();

        public DbSet<Chapter> Chapters => Set<Chapter>();

        public DbSet<Page> Pages => Set<Page>();



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<State>()
                .ToTable("MastState")        // <-- matches your SQL table name
                .HasKey(s => s.StateId);

            // Map Course entity to the correct SQL table
            modelBuilder.Entity<Course>()
                .ToTable("Course")                // <-- matches your SQL table name
                .HasKey(c => c.CourseId);

            modelBuilder.Entity<Chapter>()
               .ToTable("Chapter")                // <-- matches your SQL table name
               .HasKey(c => c.ChapterId);

            modelBuilder.Entity<Page>()
                .ToTable("Pages")                // <-- matches your SQL table name
                .HasKey(p => p.PageId);

            modelBuilder.Entity<StudentCourse>()
                .ToTable("StudentCourse")        // <-- matches your SQL table name
                .HasKey(sc => sc.StudentCourseId);
            
            modelBuilder.Entity<StudentOrder>()
                .ToTable("StudentOrder")        // <-- matches your SQL table name
                .HasKey(so => so.OrderId);

            modelBuilder.Entity<StudentOrderItem>()
                .ToTable("StudentOrderItem")        // <-- matches your SQL table name
                .HasKey(soi => soi.OrderItemId);

            modelBuilder.Entity<StudentPayment>()
                .ToTable("StudentPayment")        // <-- matches your SQL table name
                .HasKey(sp => sp.PaymentId);

            modelBuilder.Entity<MastBillItem>()
                .ToTable("MastBillItem")        // <-- matches your SQL table name
                .HasKey(mbi => mbi.MastBillItemId);

            base.OnModelCreating(modelBuilder);
        }

    }
}
