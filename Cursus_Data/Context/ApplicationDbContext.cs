using Cursus.Models;
using Cursus_Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cursus_Api.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseOfAccount> CourseOfAccounts { get; set; }
        public DbSet<History> Histories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Messages> Messages { get; set; }
        public DbSet<Lesson> Lessons { get; set; }
        public DbSet<CartDetail> CartDetails { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Response> Responses { get; set; }
        public DbSet<Mark> Marks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CourseOfAccount>()
            .HasKey(ca => ca.Id);

            modelBuilder.Entity<CourseOfAccount>()
                .HasOne(ca => ca.Course)
                .WithMany(c => c.CourseOfAccounts)
                .HasForeignKey(ca => ca.CourseId)
                .OnDelete(DeleteBehavior.Restrict); // or NoAction

            modelBuilder.Entity<CourseOfAccount>()
                .HasOne(ca => ca.Account)
                .WithMany(a => a.CourseOfAccounts)
                .HasForeignKey(ca => ca.AccountId)
                .OnDelete(DeleteBehavior.Restrict); // or NoAction

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Account)
                .WithMany(c => c.Courses)
                .HasForeignKey(c => c.AccountId)
                .OnDelete(DeleteBehavior.Restrict); // hoặc NoAction

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Category)
                .WithMany(c => c.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Lesson>()
              .HasOne(c => c.Course)
              .WithMany(c => c.Lessons)
              .HasForeignKey(c => c.CourseId)
              .OnDelete(DeleteBehavior.Restrict);



            // Cấu hình cho Message
            modelBuilder.Entity<Messages>()
                .HasOne(m => m.Sender)
                .WithMany(a => a.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Messages>()
                .HasOne(m => m.Receiver)
                .WithMany(a => a.ReceivedMessages)
                .HasForeignKey(m => m.ReceiverId)
                            .OnDelete(DeleteBehavior.Restrict);

            // Các cấu hình khác cho các thực thể khác

            modelBuilder.Entity<OrderDetail>()
               .HasKey(ca => ca.OrderDetailId);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(ca => ca.Order)
                .WithMany(c => c.OrderDetails)
                .HasForeignKey(ca => ca.OrderId)
                .OnDelete(DeleteBehavior.Restrict); // hoặc NoAction

            modelBuilder.Entity<OrderDetail>()
                .HasOne(ca => ca.Course)
                .WithMany(a => a.OrderDetails)
                .HasForeignKey(ca => ca.CourseId)
                .OnDelete(DeleteBehavior.Restrict); // hoặc NoAction
            modelBuilder.Entity<Response>()
     .HasKey(r => r.Id);

            modelBuilder.Entity<Response>()
                .HasOne(r => r.student)
                .WithMany(ca => ca.Responses)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Response>()
                .HasOne(r => r.Question)
                .WithMany(q => q.Responses)
                .HasForeignKey(r => r.QuestionId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Response>()
                .HasOne(r => r.Answer)
                .WithMany(a => a.Responses)
                .HasForeignKey(r => r.AnswerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Response>()
                .HasOne(r => r.Quiz)
                .WithMany(q => q.Responses)
                .HasForeignKey(r => r.QuizId)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
