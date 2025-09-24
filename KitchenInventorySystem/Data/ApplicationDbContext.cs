using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KitchenInventorySystem.Models;

namespace KitchenInventorySystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Balance> Balances { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<StockProduct> StockProducts { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Payable> Payables { get; set; }
        public DbSet<TermDate> TermDates { get; set; }
        public DbSet<Deduction> Deductions { get; set; }
        public DbSet<BusExpense> BusExpenses { get; set; }
        public DbSet<Class> Classes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Student>(entity =>
            {
                entity.HasKey(e => e.AdmissionNumber);
                entity.Property(e => e.AdmissionNumber).HasMaxLength(20);
                entity.Property(e => e.Surname).HasMaxLength(100).IsRequired();
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Gender).HasMaxLength(10).IsRequired();
                entity.Property(e => e.ClassAdmitted).HasMaxLength(20).IsRequired();
                entity.Property(e => e.TermAdmitted).HasMaxLength(10).IsRequired();
                entity.Property(e => e.YearAdmitted).HasMaxLength(10).IsRequired();
                entity.Property(e => e.CurrentClass).HasMaxLength(20).IsRequired();
                entity.Property(e => e.CurrentTerm).HasMaxLength(10).IsRequired();
                entity.Property(e => e.CurrentYear).HasMaxLength(10).IsRequired();
                entity.Property(e => e.ContactNumber1).HasMaxLength(20).IsRequired();
                entity.Property(e => e.ContactNumber2).HasMaxLength(20);
                entity.Property(e => e.SpecialDiet).HasDefaultValue(false);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("datetime('now')");

                entity.HasIndex(e => e.CurrentClass);
                entity.HasIndex(e => e.AdmissionNumber);
            });

            builder.Entity<Balance>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AdmissionNumber).HasMaxLength(20).IsRequired();
                entity.Property(e => e.BalanceAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(e => e.LastUpdated).HasDefaultValueSql("datetime('now')");

                entity.HasOne(e => e.Student)
                    .WithOne(s => s.Balance)
                    .HasForeignKey<Balance>(e => e.AdmissionNumber)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.AdmissionNumber);
            });

            builder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AdmissionNumber).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.PaymentCategory).HasMaxLength(100).IsRequired();
                entity.Property(e => e.PaymentMethod).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(e => e.AdmissionNumber)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.AdmissionNumber);
                entity.HasIndex(e => e.PaymentDate);
            });

            builder.Entity<ProductCategory>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CategoryName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");

                entity.HasIndex(e => e.CategoryName).IsUnique();
            });

            builder.Entity<StockProduct>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ProductName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");

                entity.HasOne(e => e.Category)
                    .WithMany(c => c.StockProducts)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.CategoryId);
            });

            builder.Entity<Stock>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.QuantityDelivered).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.PricePerUnit).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.TotalCost).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Supplier).HasMaxLength(200);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");

                entity.HasOne(e => e.Product)
                    .WithMany(p => p.StockEntries)
                    .HasForeignKey(e => e.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.ProductId);
                entity.HasIndex(e => e.DateOfDelivery);
            });

            builder.Entity<Payable>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
                entity.Property(e => e.AmountPayable).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");
                entity.Property(e => e.ModifiedDate).HasDefaultValueSql("datetime('now')");

                entity.HasIndex(e => e.Category).IsUnique();
            });

            builder.Entity<Deduction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AdmissionNumber).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Reason).HasMaxLength(500).IsRequired();
                entity.Property(e => e.DeductionType).HasMaxLength(100).IsRequired();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Deductions)
                    .HasForeignKey(e => e.AdmissionNumber)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<TermDate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TermName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Year).HasMaxLength(10).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(false);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");
            });

            builder.Entity<BusExpense>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500).IsRequired();
                entity.Property(e => e.ExpenseType).HasMaxLength(100).IsRequired();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");
            });

            builder.Entity<Class>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ClassName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.ClassLevel).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("datetime('now')");

                entity.HasIndex(e => e.ClassName).IsUnique();
            });

            SeedData(builder);
        }

        private static void SeedData(ModelBuilder builder)
        {
            builder.Entity<ProductCategory>().HasData(
                new ProductCategory { Id = 1, CategoryName = "Food Items", Description = "General food products for kitchen" },
                new ProductCategory { Id = 2, CategoryName = "Beverages", Description = "Drinks and beverages" },
                new ProductCategory { Id = 3, CategoryName = "Cleaning Supplies", Description = "Cleaning and maintenance supplies" },
                new ProductCategory { Id = 4, CategoryName = "Kitchen Equipment", Description = "Kitchen tools and equipment" }
            );

            builder.Entity<Payable>().HasData(
                new Payable { Id = 1, Category = "Breakfast", AmountPayable = 50.00m, Description = "Daily breakfast fee" },
                new Payable { Id = 2, Category = "Lunch", AmountPayable = 80.00m, Description = "Daily lunch fee" },
                new Payable { Id = 3, Category = "Dinner", AmountPayable = 70.00m, Description = "Daily dinner fee" },
                new Payable { Id = 4, Category = "Snacks", AmountPayable = 30.00m, Description = "Daily snacks fee" }
            );

            builder.Entity<Class>().HasData(
                new Class { Id = 1, ClassName = "Form 1", ClassLevel = "Secondary", Description = "First year secondary school" },
                new Class { Id = 2, ClassName = "Form 2", ClassLevel = "Secondary", Description = "Second year secondary school" },
                new Class { Id = 3, ClassName = "Form 3", ClassLevel = "Secondary", Description = "Third year secondary school" },
                new Class { Id = 4, ClassName = "Form 4", ClassLevel = "Secondary", Description = "Fourth year secondary school" }
            );
        }
    }
}
