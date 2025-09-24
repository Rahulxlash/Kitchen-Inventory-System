using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitchenInventorySystem.Data;
using KitchenInventorySystem.Models;
using Microsoft.AspNetCore.Authorization;

namespace KitchenInventorySystem.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> StudentBalances(string classFilter = "", string searchString = "")
        {
            ViewData["ClassFilter"] = classFilter;
            ViewData["SearchString"] = searchString;

            var students = from s in _context.Students.Include(s => s.Balance)
                          select s;

            if (!String.IsNullOrEmpty(classFilter))
            {
                students = students.Where(s => s.CurrentClass == classFilter);
            }

            if (!String.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.AdmissionNumber.Contains(searchString)
                                       || s.Surname.Contains(searchString)
                                       || s.FirstName.Contains(searchString));
            }

            var balanceReport = await students
                .Select(s => new StudentBalanceReportViewModel
                {
                    AdmissionNumber = s.AdmissionNumber,
                    StudentName = s.FullName,
                    CurrentClass = s.CurrentClass,
                    Balance = s.Balance != null ? s.Balance.BalanceAmount : 0,
                    LastPaymentDate = _context.Payments
                        .Where(p => p.AdmissionNumber == s.AdmissionNumber)
                        .OrderByDescending(p => p.PaymentDate)
                        .Select(p => p.PaymentDate)
                        .FirstOrDefault()
                })
                .OrderBy(s => s.CurrentClass)
                .ThenBy(s => s.StudentName)
                .ToListAsync();

            ViewBag.Classes = await _context.Students
                .Select(s => s.CurrentClass)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return View(balanceReport);
        }

        public async Task<IActionResult> PaymentHistory(DateTime? fromDate, DateTime? toDate, string classFilter = "")
        {
            ViewData["FromDate"] = fromDate;
            ViewData["ToDate"] = toDate;
            ViewData["ClassFilter"] = classFilter;

            var payments = from p in _context.Payments.Include(p => p.Student)
                          select p;

            if (fromDate.HasValue)
            {
                payments = payments.Where(p => p.PaymentDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                payments = payments.Where(p => p.PaymentDate <= toDate.Value);
            }

            if (!String.IsNullOrEmpty(classFilter))
            {
                payments = payments.Where(p => p.Student.CurrentClass == classFilter);
            }

            var paymentReport = await payments
                .Select(p => new PaymentReportViewModel
                {
                    PaymentDate = p.PaymentDate,
                    AdmissionNumber = p.AdmissionNumber,
                    StudentName = p.Student.FullName,
                    CurrentClass = p.Student.CurrentClass,
                    Amount = p.Amount,
                    Category = p.PaymentCategory,
                    PaymentMethod = p.PaymentMethod ?? "Not specified"
                })
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            ViewBag.Classes = await _context.Students
                .Select(s => s.CurrentClass)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.TotalAmount = paymentReport.Sum(p => p.Amount);

            return View(paymentReport);
        }

        public async Task<IActionResult> ClassSummary()
        {
            var classSummary = await _context.Students
                .Include(s => s.Balance)
                .GroupBy(s => s.CurrentClass)
                .Select(g => new ClassSummaryReportViewModel
                {
                    ClassName = g.Key,
                    TotalStudents = g.Count(),
                    MaleStudents = g.Count(s => s.Gender == "Male"),
                    FemaleStudents = g.Count(s => s.Gender == "Female"),
                    TotalBalance = g.Sum(s => s.Balance != null ? s.Balance.BalanceAmount : 0),
                    AverageBalance = g.Average(s => s.Balance != null ? s.Balance.BalanceAmount : 0),
                    StudentsWithPositiveBalance = g.Count(s => s.Balance != null && s.Balance.BalanceAmount > 0),
                    StudentsWithNegativeBalance = g.Count(s => s.Balance != null && s.Balance.BalanceAmount < 0)
                })
                .OrderBy(c => c.ClassName)
                .ToListAsync();

            return View(classSummary);
        }

        public async Task<IActionResult> InventorySummary()
        {
            var inventoryReport = await _context.ProductCategories
                .Select(c => new InventorySummaryReportViewModel
                {
                    CategoryName = c.CategoryName,
                    TotalProducts = c.StockProducts.Count(),
                    TotalStockValue = c.StockProducts
                        .SelectMany(p => p.StockEntries)
                        .Sum(s => s.TotalCost),
                    TotalQuantity = c.StockProducts
                        .SelectMany(p => p.StockEntries)
                        .Sum(s => s.QuantityDelivered),
                    LastDeliveryDate = c.StockProducts
                        .SelectMany(p => p.StockEntries)
                        .Max(s => (DateTime?)s.DateOfDelivery)
                })
                .OrderBy(i => i.CategoryName)
                .ToListAsync();

            return View(inventoryReport);
        }

        public async Task<IActionResult> DeductionReport(DateTime? fromDate, DateTime? toDate, string classFilter = "")
        {
            ViewData["FromDate"] = fromDate;
            ViewData["ToDate"] = toDate;
            ViewData["ClassFilter"] = classFilter;

            var deductions = from d in _context.Deductions.Include(d => d.Student)
                            select d;

            if (fromDate.HasValue)
            {
                deductions = deductions.Where(d => d.DeductionDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                deductions = deductions.Where(d => d.DeductionDate <= toDate.Value);
            }

            if (!String.IsNullOrEmpty(classFilter))
            {
                deductions = deductions.Where(d => d.Student.CurrentClass == classFilter);
            }

            var deductionReport = await deductions
                .Select(d => new DeductionReportViewModel
                {
                    DeductionDate = d.DeductionDate,
                    AdmissionNumber = d.AdmissionNumber,
                    StudentName = d.Student.FullName,
                    CurrentClass = d.Student.CurrentClass,
                    Amount = d.Amount,
                    DeductionType = d.DeductionType,
                    Reason = d.Reason
                })
                .OrderByDescending(d => d.DeductionDate)
                .ToListAsync();

            ViewBag.Classes = await _context.Students
                .Select(s => s.CurrentClass)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.TotalDeductions = deductionReport.Sum(d => d.Amount);

            return View(deductionReport);
        }
    }

    public class StudentBalanceReportViewModel
    {
        public string AdmissionNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CurrentClass { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public DateTime? LastPaymentDate { get; set; }
    }

    public class PaymentReportViewModel
    {
        public DateTime PaymentDate { get; set; }
        public string AdmissionNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CurrentClass { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
    }

    public class ClassSummaryReportViewModel
    {
        public string ClassName { get; set; } = string.Empty;
        public int TotalStudents { get; set; }
        public int MaleStudents { get; set; }
        public int FemaleStudents { get; set; }
        public decimal TotalBalance { get; set; }
        public decimal AverageBalance { get; set; }
        public int StudentsWithPositiveBalance { get; set; }
        public int StudentsWithNegativeBalance { get; set; }
    }

    public class InventorySummaryReportViewModel
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalProducts { get; set; }
        public decimal TotalStockValue { get; set; }
        public decimal TotalQuantity { get; set; }
        public DateTime? LastDeliveryDate { get; set; }
    }

    public class DeductionReportViewModel
    {
        public DateTime DeductionDate { get; set; }
        public string AdmissionNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string CurrentClass { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string DeductionType { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }
}
