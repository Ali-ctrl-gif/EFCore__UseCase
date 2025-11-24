using EFCore.Application.Contracts.Product;
using Microsoft.AspNetCore.Mvc;

namespace EFCore__UseCase.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductApplication _productApplication;

        public ProductController(IProductApplication productApplication)
        {
            _productApplication = productApplication;
        }

        // GET: Products
        public IActionResult Index(string name, bool isRemoved)
        {
            var searchModel = new ProductSearchModel
            {
                Name = name,
                IsRemoved = isRemoved
            };

            var model = _productApplication.Search(searchModel);
            return View(model);
        }


        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: Products/Create
        [HttpPost]
        public IActionResult Create(CreateProduct command)
        {
            if (!ModelState.IsValid)
                return View(command);

            _productApplication.Create(command);
            return RedirectToAction("Index");
        }


        // GET: Products/Edit/5
        public IActionResult Edit(int id)
        {
            var product = _productApplication.GetDetails(id);
            if (product == null)
                return RedirectToAction("Index");

            return View(product);
        }


        // POST: Products/Edit
        [HttpPost]
        public IActionResult Edit(EditProduct command)
        {
            if (!ModelState.IsValid)
                return View(command);

            _productApplication.Edit(command);
            return RedirectToAction("Index");
        }


        public IActionResult Remove(int id)
        {
            _productApplication.Remove(id);
            return RedirectToAction("Index");
        }

        public IActionResult Restore(int id)
        {
            _productApplication.Restore(id);
            return RedirectToAction("Index");
        }
    }
}
