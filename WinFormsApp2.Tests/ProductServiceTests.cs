using WinFormsApp2.Services;
using Xunit;

namespace WinFormsApp2.Tests;

[Collection("database")]
public class ProductServiceTests
{
    [Fact]
    public void AddAndUpdate_ValidateInputAndSave()
    {
        TestDb.ResetToNewSchema();

        ProductService.AddProduct("Mouse", 5, 450.25m, 750.50m);
        Assert.Equal(5, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(450.25m, TestDb.Scalar<decimal>("SELECT price FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(750.50m, TestDb.Scalar<decimal>("SELECT retail FROM dbo.product WHERE name = N'Mouse'"));

        var dup = Assert.Throws<ValidationException>(() =>
            ProductService.AddProduct("Mouse", 1, 1m, 1m));
        Assert.Contains("already exists", dup.Message);

        Assert.Throws<ValidationException>(() => ProductService.AddProduct("", 1, 1m, 1m));
        Assert.Throws<ValidationException>(() => ProductService.AddProduct("Bad", -1, 1m, 1m));
        Assert.Throws<ValidationException>(() => ProductService.AddProduct("Bad", 1, -1m, 1m));
        Assert.Throws<ValidationException>(() => ProductService.AddProduct("Bad", 1, 1m, -1m));

        ProductService.UpdateProduct("Mouse", 7, 400m, 700m);
        Assert.Equal(7, TestDb.Scalar<int>("SELECT qty FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(400m, TestDb.Scalar<decimal>("SELECT price FROM dbo.product WHERE name = N'Mouse'"));
        Assert.Equal(700m, TestDb.Scalar<decimal>("SELECT retail FROM dbo.product WHERE name = N'Mouse'"));

        Assert.Throws<ValidationException>(() => ProductService.UpdateProduct("Mouse", -1, 400m, 700m));
        Assert.Throws<ValidationException>(() => ProductService.UpdateProduct("Missing", 1, 1m, 1m));
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.product"));
    }
}
