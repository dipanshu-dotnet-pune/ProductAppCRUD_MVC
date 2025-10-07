using Microsoft.AspNetCore.Mvc;
using ProductApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProductApp.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Rice", Price = 100 },
            new Product { Id = 2, Name = "Chapati", Price = 10 },
            new Product { Id = 2, Name = "Sushi", Price = 700 }
        };

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult DisplayAllProducts()
        {
            return View(products);
        }

        [HttpGet]
        public IActionResult DisplayProductById()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DisplayProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                ViewBag.Message = "Product not found.";
            return View(product);
        }


        [HttpGet]
        public IActionResult AddNewProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddNewProduct(Product product)
        {
            if (ModelState.IsValid)
            {
                products.Add(product);
                return RedirectToAction("DisplayAllProducts");
            }
            return View(product);
        }

        // Update 
        [HttpGet]
        public IActionResult UpdateProductPrice()
        {
            return View();
        }

        [HttpPost]
        public IActionResult UpdateProductPrice(int id, decimal price)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                product.Price = price;
                return RedirectToAction("DisplayAllProducts");
            }

            ViewBag.Message = "Product not found.";
            return View();
        }

        // Delete 
        [HttpGet]
        public IActionResult DeleteProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                products.Remove(product);
                return RedirectToAction("DisplayAllProducts");
            }

            ViewBag.Message = "Product not found.";
            return View();
        }
    }
}