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

        public DbSet<Account>       Accounts       => Set<Account>();
        public DbSet<Product>       Products       => Set<Product>();
        public DbSet<Customer>      Customers      => Set<Customer>();
        public DbSet<InvoiceRecord> Invoices       => Set<InvoiceRecord>();
        public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();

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
                e.Property(d => d.Discount).HasColumnName("discount").HasDefaultValue(0.0).IsRequired();
                e.Property(d => d.Tp).HasColumnName("tp").HasColumnType("decimal(18,2)").IsRequired();
                e.Property(d => d.Cname).HasColumnName("cname").HasMaxLength(200).IsRequired();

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
        }
    }
}
