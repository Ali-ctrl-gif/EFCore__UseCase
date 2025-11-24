using EFCore.Application;
using EFCore.Application.Contracts.ProductCategory;
using EFCore__UseCase.Models;
using EFCore__UseCase.Models.EFCore__UseCase.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EFCore__UseCase.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductCategoryApplication _productCategoryApplication;

        public HomeController(IProductCategoryApplication productCategoryApplication)
        {
            _productCategoryApplication = productCategoryApplication;
        }

        // GET
        public IActionResult CreateProductCategory()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult CreateProductCategory(CreateProductCategoryModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var command = new CreateProductCategory
            {
                Name = model.Name
            };

            _productCategoryApplication.Create(command);

            return RedirectToAction("ProductCategory");
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ProductCategory(string name)
        {
            var productCategories = _productCategoryApplication.Search(name);

            var model = new ProductCategoryModel
            {
                ProductCategories = productCategories
            };

            return View(model);
        }
        public IActionResult Edit(int id)
        {
            var model = _productCategoryApplication.GetDetails(id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(EditProductCategory command)
        {
            if (!ModelState.IsValid)
                return View(command);

            _productCategoryApplication.Edit(command);

            return RedirectToAction("ProductCategory");
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
