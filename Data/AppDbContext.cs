using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Models;

namespace WinFormsApp2.Data
{
    /// <summary>
    /// EF Core DbContext for the AP_Project database.
    /// All table/column mappings are explicit to match the existing schema exactly.
    /// Note: The Invoice model is named InvoiceRecord to avoid collision with the
    /// Invoice UserControl form class in the same project namespace.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Account>           Accounts           => Set<Account>();
        public DbSet<Product>           Products           => Set<Product>();
        public DbSet<Customer>          Customers          => Set<Customer>();
        public DbSet<InvoiceRecord>     Invoices           => Set<InvoiceRecord>();
        public DbSet<InvoiceDetail>     InvoiceDetails     => Set<InvoiceDetail>();
        public DbSet<Payment>           Payments           => Set<Payment>();
        public DbSet<PaymentAllocation> PaymentAllocations => Set<PaymentAllocation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── accounts ──────────────────────────────────────────────
            modelBuilder.Entity<Account>(e =>
            {
                e.ToTable("accounts");
                e.HasKey(a => a.Username);
                e.Property(a => a.Username).HasColumnName("Username").HasMaxLength(100).IsRequired();
                e.Property(a => a.Password).HasColumnName("Password").HasMaxLength(200).IsRequired();
            });

            // ── product ───────────────────────────────────────────────
            modelBuilder.Entity<Product>(e =>
            {
                e.ToTable("product");
                e.HasKey(p => p.Id);
                e.Property(p => p.Id).HasColumnName("id").ValueGeneratedOnAdd();
                e.Property(p => p.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
                e.HasIndex(p => p.Name).IsUnique();
                e.Property(p => p.Qty).HasColumnName("qty").HasDefaultValue(0).IsRequired();
                e.Property(p => p.Price).HasColumnName("price").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(p => p.Retail).HasColumnName("retail").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
            });

            // ── customer ──────────────────────────────────────────────
            modelBuilder.Entity<Customer>(e =>
            {
                e.ToTable("customer");
                e.HasKey(c => c.Cname);
                e.Property(c => c.Cname).HasColumnName("cname").HasMaxLength(200).IsRequired();
                e.Property(c => c.Credit).HasColumnName("credit").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                // CRITICAL: preserve the original typo "recieved"
                e.Property(c => c.Recieved).HasColumnName("recieved").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(c => c.Sale).HasColumnName("sale").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
            });

            // ── invoice ───────────────────────────────────────────────
            modelBuilder.Entity<InvoiceRecord>(e =>
            {
                e.ToTable("invoice");
                e.HasKey(i => i.Id);
                // NOT identity — manually managed
                e.Property(i => i.Id).HasColumnName("id").ValueGeneratedNever();
                e.Property(i => i.CustomerName).HasColumnName("customer_name").HasMaxLength(200).IsRequired();
                e.Property(i => i.InvoicePath).HasColumnName("invoice_path").HasMaxLength(500).IsRequired(false);
                e.Property(i => i.Date).HasColumnName("date").HasDefaultValueSql("GETDATE()").IsRequired();
                e.Property(i => i.Sale).HasColumnName("sale").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(i => i.Profit).HasColumnName("profit").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(i => i.Loss).HasColumnName("loss").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(i => i.Purchase).HasColumnName("purchase").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(i => i.Receive).HasColumnName("receive").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();
                e.Property(i => i.Credit).HasColumnName("credit").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();

                e.HasIndex(i => i.CustomerName).HasDatabaseName("IX_invoice_customer_name");
                e.HasIndex(i => i.Date).HasDatabaseName("IX_invoice_date");

                // FK → customer(cname)
                e.HasOne(i => i.Customer)
                 .WithMany(c => c.Invoices)
                 .HasForeignKey(i => i.CustomerName)
                 .HasConstraintName("FK_invoice_customer")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── invoicedetail ─────────────────────────────────────────
            modelBuilder.Entity<InvoiceDetail>(e =>
            {
                e.ToTable("invoicedetail");
                // Composite PK: (invoiceid, Pname)
                e.HasKey(d => new { d.InvoiceId, d.Pname });
                e.Property(d => d.InvoiceId).HasColumnName("invoiceid").IsRequired();
                e.Property(d => d.Pname).HasColumnName("Pname").HasMaxLength(200).IsRequired();
                e.Property(d => d.Qty).HasColumnName("Qty").IsRequired();
                e.Property(d => d.Price).HasColumnName("price").HasColumnType("decimal(18,2)").IsRequired();
                e.Property(d => d.Discount).HasColumnName("discount").HasColumnType("decimal(5,2)").HasDefaultValue(0m).IsRequired();
                e.Property(d => d.Tp).HasColumnName("tp").HasColumnType("decimal(18,2)").IsRequired();
                e.Property(d => d.Cname).HasColumnName("cname").HasMaxLength(200).IsRequired();
                e.Property(d => d.Cost).HasColumnName("cost").HasColumnType("decimal(18,2)").HasDefaultValue(0m).IsRequired();

                e.HasIndex(d => d.Cname).HasDatabaseName("IX_invoicedetail_cname");

                // FK → invoice(id) ON DELETE CASCADE
                e.HasOne(d => d.Invoice)
                 .WithMany(i => i.InvoiceDetails)
                 .HasForeignKey(d => d.InvoiceId)
                 .HasConstraintName("FK_invoicedetail_invoice")
                 .OnDelete(DeleteBehavior.Cascade);

                // FK → customer(cname)
                e.HasOne(d => d.Customer)
                 .WithMany(c => c.InvoiceDetails)
                 .HasForeignKey(d => d.Cname)
                 .HasConstraintName("FK_invoicedetail_customer")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── payment ───────────────────────────────────────────────
            modelBuilder.Entity<Payment>(e =>
            {
                e.ToTable("payment");
                e.HasKey(p => p.Id);
                e.Property(p => p.Id).HasColumnName("id").ValueGeneratedOnAdd();
                e.Property(p => p.Cname).HasColumnName("cname").HasMaxLength(200).IsRequired();
                e.Property(p => p.Amount).HasColumnName("amount").HasColumnType("decimal(18,2)").IsRequired();
                e.Property(p => p.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("GETDATE()").IsRequired();
                e.Property(p => p.IsMigrated).HasColumnName("is_migrated").HasDefaultValue(false).IsRequired();

                e.HasOne(p => p.Customer)
                 .WithMany(c => c.Payments)
                 .HasForeignKey(p => p.Cname)
                 .HasConstraintName("FK_payment_customer")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── payment_allocation ────────────────────────────────────
            modelBuilder.Entity<PaymentAllocation>(e =>
            {
                e.ToTable("payment_allocation");
                e.HasKey(a => new { a.PaymentId, a.InvoiceId });
                e.Property(a => a.PaymentId).HasColumnName("payment_id").IsRequired();
                e.Property(a => a.InvoiceId).HasColumnName("invoiceid").IsRequired();
                e.Property(a => a.Amount).HasColumnName("amount").HasColumnType("decimal(18,2)").IsRequired();

                e.HasOne(a => a.Payment)
                 .WithMany(p => p.Allocations)
                 .HasForeignKey(a => a.PaymentId)
                 .HasConstraintName("FK_payment_allocation_payment")
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(a => a.Invoice)
                 .WithMany(i => i.PaymentAllocations)
                 .HasForeignKey(a => a.InvoiceId)
                 .HasConstraintName("FK_payment_allocation_invoice")
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
