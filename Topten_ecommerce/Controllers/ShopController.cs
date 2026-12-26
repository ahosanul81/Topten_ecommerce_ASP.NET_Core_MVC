using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Topten_ecommerce.Helper;
using Topten_ecommerce.Models;
using Topten_ecommerce.Models.ViewModel;

namespace Topten_ecommerce.Controllers
{
    public class ShopController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly ProductDbContext db;
        public ShopController(IWebHostEnvironment env, ProductDbContext db)
        {
            _env = env;
            this.db = db;
        }
        public async Task<IActionResult> Index()
        {
            var products = await db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Discount)
                    .Include(p => p.Stock)
                    .ToListAsync();
            ViewBag.User = HttpContext.Session.GetObject<LoginVM>("user");
            return View(products);
        }

        public IActionResult Create()
        {
            LoginVM u = HttpContext.Session.GetObject<LoginVM>("user");
            ViewBag.User = u;
            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        [ActionName("Create")]
        public async Task<IActionResult> Create(ProductVM pvm)
        {
            LoginVM u = HttpContext.Session.GetObject<LoginVM>("user");
            if (u == null)
            {
                return Redirect("/Account/Login");
            }

            if (ModelState.IsValid)
            {
                Product p = new Product()
                {
                    ProductName = pvm.ProductName,
                    CategoryId = pvm.CategoryId,
                    Price = pvm.Price,
                    UpdatedAt = DateTime.UtcNow
                };

                if (pvm.ImageFile != null)
                {
                    string wroot = _env.WebRootPath;
                    string folder = "Images";
                    string fileName = DateTime.Now.Ticks.ToString() + Path.GetFileName(pvm.ImageFile.FileName);
                    string filePath = Path.Combine(wroot, folder, fileName);
                    using (FileStream f = new FileStream(filePath, FileMode.Create))
                    {
                        await pvm.ImageFile.CopyToAsync(f);
                        p.ImageUrl = "/" + folder + "/" + fileName;
                    }
                }

                db.Products.Add(p);
                await db.SaveChangesAsync();
                ViewBag.User = u;
                return RedirectToAction("Index");
            }
            ViewBag.User = u;
            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "CategoryName");
            return View(pvm);
        }


        public async Task<IActionResult> Details(int id)
        {
            Product product = await db.Products.Include(p => p.Category)
                            .Include(p => p.Category)
                            .Include(p => p.Discount)
                            .Include(p => p.Stock)
                            .FirstOrDefaultAsync(p => p.ProductId == id);
            return View(product);
        }
    }
}
