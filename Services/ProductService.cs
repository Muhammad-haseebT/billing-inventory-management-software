using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    /// <summary>
    /// Product add/update write paths. One AppDbContext, one transaction each.
    /// No MessageBox calls in this class.
    /// </summary>
    public static class ProductService
    {
        public static void AddProduct(string name, int qty, decimal costPrice, decimal retailPrice)
        {
            name = (name ?? string.Empty).Trim();
            ValidateProduct(name, qty, costPrice, retailPrice);

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction();
            try
            {
                if (ctx.Products.Any(p => p.Name == name))
                    throw new ValidationException($"A product named '{name}' already exists.");

                ctx.Products.Add(new Product
                {
                    Name = name,
                    Qty = qty,
                    Price = Money.Round(costPrice),
                    Retail = Money.Round(retailPrice)
                });

                ctx.SaveChanges();
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static void UpdateProduct(string name, int qty, decimal costPrice, decimal retailPrice)
        {
            name = (name ?? string.Empty).Trim();
            ValidateProduct(name, qty, costPrice, retailPrice);

            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction();
            try
            {
                var product = ctx.Products.FirstOrDefault(p => p.Name == name)
                    ?? throw new ValidationException("Product not found.");

                product.Qty = qty;
                product.Price = Money.Round(costPrice);
                product.Retail = Money.Round(retailPrice);

                ctx.SaveChanges();
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static void ValidateProduct(string name, int qty, decimal costPrice, decimal retailPrice)
        {
            if (string.IsNullOrEmpty(name))
                throw new ValidationException("Product Name is required.");
            if (name.Length > 200)
                throw new ValidationException("Product Name is too long (max 200 characters).");
            if (qty < 0)
                throw new ValidationException("Quantity cannot be negative.");
            if (costPrice < 0)
                throw new ValidationException("Purchase Price cannot be negative.");
            if (retailPrice < 0)
                throw new ValidationException("Retail Price cannot be negative.");
        }
    }
}
