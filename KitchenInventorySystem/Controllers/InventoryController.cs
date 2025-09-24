using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitchenInventorySystem.Data;
using KitchenInventorySystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KitchenInventorySystem.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stockSummary = await _context.Stocks
                .Include(s => s.Product)
                .ThenInclude(p => p.Category)
                .GroupBy(s => s.ProductId)
                .Select(g => new StockSummaryViewModel
                {
                    ProductId = g.Key,
                    ProductName = g.First().Product.ProductName,
                    CategoryName = g.First().Product.Category.CategoryName,
                    TotalQuantity = g.Sum(s => s.QuantityDelivered),
                    TotalValue = g.Sum(s => s.TotalCost),
                    LastDeliveryDate = g.Max(s => s.DateOfDelivery),
                    AveragePrice = g.Average(s => s.PricePerUnit)
                })
                .OrderBy(s => s.CategoryName)
                .ThenBy(s => s.ProductName)
                .ToListAsync();

            return View(stockSummary);
        }

        public async Task<IActionResult> Products(string searchString, int? categoryId)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["CategoryId"] = categoryId;

            var products = from p in _context.StockProducts.Include(p => p.Category)
                          select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.ProductName.Contains(searchString)
                                       || p.Description.Contains(searchString));
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = new SelectList(await _context.ProductCategories.ToListAsync(), "Id", "CategoryName");

            return View(await products.OrderBy(p => p.ProductName).ToListAsync());
        }

        public async Task<IActionResult> CreateProduct()
        {
            ViewBag.Categories = new SelectList(await _context.ProductCategories.ToListAsync(), "Id", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(StockProduct product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product created successfully!";
                return RedirectToAction(nameof(Products));
            }

            ViewBag.Categories = new SelectList(await _context.ProductCategories.ToListAsync(), "Id", "CategoryName", product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> AddStock(int? productId)
        {
            var viewModel = new AddStockViewModel
            {
                DateOfDelivery = DateTime.Today
            };

            if (productId.HasValue)
            {
                viewModel.ProductId = productId.Value;
                var product = await _context.StockProducts.FindAsync(productId.Value);
                if (product != null)
                {
                    viewModel.ProductName = product.ProductName;
                }
            }

            ViewBag.Products = new SelectList(
                await _context.StockProducts.Include(p => p.Category)
                    .Select(p => new { p.Id, DisplayName = $"{p.ProductName} ({p.Category.CategoryName})" })
                    .ToListAsync(), 
                "Id", "DisplayName");

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStock(AddStockViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var stock = new Stock
                {
                    ProductId = viewModel.ProductId,
                    DateOfDelivery = viewModel.DateOfDelivery,
                    QuantityDelivered = viewModel.QuantityDelivered,
                    PricePerUnit = viewModel.PricePerUnit,
                    TotalCost = viewModel.QuantityDelivered * viewModel.PricePerUnit,
                    Supplier = viewModel.Supplier
                };

                _context.Add(stock);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Stock added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Products = new SelectList(
                await _context.StockProducts.Include(p => p.Category)
                    .Select(p => new { p.Id, DisplayName = $"{p.ProductName} ({p.Category.CategoryName})" })
                    .ToListAsync(), 
                "Id", "DisplayName", viewModel.ProductId);

            return View(viewModel);
        }

        public async Task<IActionResult> StockHistory(int id)
        {
            var product = await _context.StockProducts
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var stockHistory = await _context.Stocks
                .Where(s => s.ProductId == id)
                .OrderByDescending(s => s.DateOfDelivery)
                .ToListAsync();

            ViewBag.Product = product;
            return View(stockHistory);
        }

        public async Task<IActionResult> Categories()
        {
            return View(await _context.ProductCategories.OrderBy(c => c.CategoryName).ToListAsync());
        }

        public IActionResult CreateCategory()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(ProductCategory category)
        {
            if (ModelState.IsValid)
            {
                _context.Add(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Category created successfully!";
                return RedirectToAction(nameof(Categories));
            }
            return View(category);
        }

        public async Task<IActionResult> Reports()
        {
            var reportData = new InventoryReportViewModel
            {
                TotalProducts = await _context.StockProducts.CountAsync(),
                TotalCategories = await _context.ProductCategories.CountAsync(),
                TotalStockValue = await _context.Stocks.SumAsync(s => s.TotalCost),
                LowStockItems = await GetLowStockItems(),
                RecentDeliveries = await _context.Stocks
                    .Include(s => s.Product)
                    .OrderByDescending(s => s.DateOfDelivery)
                    .Take(10)
                    .ToListAsync()
            };

            return View(reportData);
        }

        private async Task<List<StockSummaryViewModel>> GetLowStockItems()
        {
            var stockSummary = await _context.Stocks
                .Include(s => s.Product)
                .ThenInclude(p => p.Category)
                .GroupBy(s => s.ProductId)
                .Select(g => new StockSummaryViewModel
                {
                    ProductId = g.Key,
                    ProductName = g.First().Product.ProductName,
                    CategoryName = g.First().Product.Category.CategoryName,
                    TotalQuantity = g.Sum(s => s.QuantityDelivered)
                })
                .Where(s => s.TotalQuantity < 10) // Arbitrary low stock threshold
                .ToListAsync();

            return stockSummary;
        }
    }

    public class StockSummaryViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal TotalQuantity { get; set; }
        public decimal TotalValue { get; set; }
        public DateTime LastDeliveryDate { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public class AddStockViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public DateTime DateOfDelivery { get; set; }
        public decimal QuantityDelivered { get; set; }
        public decimal PricePerUnit { get; set; }
        public string? Supplier { get; set; }
    }

    public class InventoryReportViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public decimal TotalStockValue { get; set; }
        public List<StockSummaryViewModel> LowStockItems { get; set; } = new List<StockSummaryViewModel>();
        public List<Stock> RecentDeliveries { get; set; } = new List<Stock>();
    }
}
