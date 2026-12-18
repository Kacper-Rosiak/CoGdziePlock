using CoGdziePlock.Web.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoGdziePlock.Web.Data
{
    // Kontekst bazy danych – zawiera tabele aplikacji oraz tabele użytkowników (Identity)
    public class ApplicationDbContext : IdentityDbContext<AppUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // null! – właściwość uzupełni Entity Framework podczas tworzenia kontekstu
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Event> Events { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Event -> Category
            // Każde wydarzenie musi należeć do kategorii.
            // Nie można usunąć kategorii, do której przypisane są wydarzenia.
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Category)
                .WithMany(c => c.Events)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Event -> AppUser
            // Usunięcie konta użytkownika usuwa również jego zgłoszenia.
            modelBuilder.Entity<Event>()
                .HasOne(e => e.Author)
                .WithMany(u => u.Events)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
