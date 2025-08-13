using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DotNetDrinksWebUI.Controllers;
using DotNetDrinksWebUI.Data;
using DotNetDrinksWebUI.Models;

namespace DotNetDrinksWebUI.Tests
{
    [TestClass]
    public class ProductsControllerTests
    {
        private ApplicationDbContext _context;
        private ProductsController _controller;

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);
            var brand = new Brand { Id = 1, Name = "Test Brand" };
            var category = new Category { Id = 1, Name = "Test Category" };
            _context.Brands.Add(brand);
            _context.Categories.Add(category);

            _context.Products.Add(new Product
            {
                Id = 1,
                Name = "Test Product",
                BrandId = 1,
                CategoryId = 1
            });
            _context.SaveChanges();

            _controller = new ProductsController(_context);
        }

        [TestMethod]
        public async Task Delete_Get_ReturnsDeleteView_ForValidId()
        { 
            var result = await _controller.Delete(1) as ViewResult;

            // Assert
            Assert.IsNotNull(result, "Expected a ViewResult but got null");
            Assert.AreEqual("Delete", result.ViewName ?? "Delete",
                "The returned view name should be 'Delete'");
            Assert.IsInstanceOfType(result.Model, typeof(Product),
                "Model should be of type Product");
            Assert.AreEqual(1, ((Product)result.Model).Id,
                "Product ID should match the one passed");
        }
    }
}
