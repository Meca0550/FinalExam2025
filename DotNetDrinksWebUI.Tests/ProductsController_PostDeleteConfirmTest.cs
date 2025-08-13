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
    public class ProductsController_DeleteConfirmed_Tests
    {
        private ApplicationDbContext _context;
        private ProductsController _controller;

        [TestInitialize]
        public void Setup()
        {
            
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "Products_DeleteConfirmed_DB")
                .EnableSensitiveDataLogging()
                .Options;

            _context = new ApplicationDbContext(options);
            
            var brand = new Brand { Id = 1, Name = "Test Brand" };
            var category = new Category { Id = 1, Name = "Test Category" };
            _context.Brands.Add(brand);
            _context.Categories.Add(category);

            _context.Products.Add(new Product
            {
                Id = 1,
                Name = "Removable Product",
                BrandId = 1,
                CategoryId = 1,
                Price = 1.99M,
                Stock = 5,
                Image = "to-delete.jpg"
            });

            _context.Products.Add(new Product
            {
                Id = 2,
                Name = "Other Product",
                BrandId = 1,
                CategoryId = 1,
                Price = 2.99M,
                Stock = 10
            });

            _context.SaveChanges();

            _controller = new ProductsController(_context);
        }

        [TestMethod]
        public async Task DeleteConfirmed_Removes_Product_And_Redirects_To_Index()
        {
           
            var idToDelete = 1;
            var existing = await _context.Products.FindAsync(idToDelete);
            Assert.IsNotNull(existing, "Precondition failed: product to delete should exist before calling DeleteConfirmed.");

            var actionResult = await _controller.DeleteConfirmed(idToDelete);

            var redirect = actionResult as RedirectToActionResult;
            Assert.IsNotNull(redirect, "Expected a RedirectToActionResult.");
            Assert.AreEqual("Index", redirect.ActionName, "Should redirect to Index after deletion.");

            var deleted = await _context.Products.FindAsync(idToDelete);
            Assert.IsNull(deleted, "Product should have been removed from the database.");

            var stillThere = await _context.Products.FindAsync(2);
            Assert.IsNotNull(stillThere, "Other products should not be affected by the deletion.");
        }
    }
}
