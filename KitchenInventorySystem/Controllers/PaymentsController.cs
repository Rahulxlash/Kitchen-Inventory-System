using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitchenInventorySystem.Data;
using KitchenInventorySystem.Models;
using KitchenInventorySystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace KitchenInventorySystem.Controllers
{
    [Authorize]
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, DateTime? fromDate, DateTime? toDate, int? pageNumber)
        {
            ViewData["CurrentFilter"] = searchString;
            ViewData["FromDate"] = fromDate;
            ViewData["ToDate"] = toDate;

            var payments = from p in _context.Payments.Include(p => p.Student)
                          select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                payments = payments.Where(p => p.AdmissionNumber.Contains(searchString)
                                       || p.Student.Surname.Contains(searchString)
                                       || p.Student.FirstName.Contains(searchString)
                                       || p.PaymentCategory.Contains(searchString));
            }

            if (fromDate.HasValue)
            {
                payments = payments.Where(p => p.PaymentDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                payments = payments.Where(p => p.PaymentDate <= toDate.Value);
            }

            payments = payments.OrderByDescending(p => p.PaymentDate);

            int pageSize = 20;
            return View(await PaginatedList<Payment>.CreateAsync(payments.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        public async Task<IActionResult> Create(string admissionNumber = "")
        {
            var viewModel = new PaymentViewModel
            {
                AdmissionNumber = admissionNumber,
                PaymentDate = DateTime.Today
            };

            if (!string.IsNullOrEmpty(admissionNumber))
            {
                await PopulateStudentInfo(viewModel);
            }

            await PopulateDropDownLists();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PaymentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var student = await _context.Students.FindAsync(viewModel.AdmissionNumber);
                if (student == null)
                {
                    ModelState.AddModelError("AdmissionNumber", "Student not found.");
                    await PopulateDropDownLists();
                    return View(viewModel);
                }

                var payment = new Payment
                {
                    AdmissionNumber = viewModel.AdmissionNumber,
                    Amount = viewModel.Amount,
                    PaymentDate = viewModel.PaymentDate,
                    PaymentCategory = viewModel.PaymentCategory,
                    PaymentMethod = viewModel.PaymentMethod,
                    Description = viewModel.Description
                };

                _context.Add(payment);

                var balance = await _context.Balances.FirstOrDefaultAsync(b => b.AdmissionNumber == viewModel.AdmissionNumber);
                if (balance == null)
                {
                    balance = new Balance
                    {
                        AdmissionNumber = viewModel.AdmissionNumber,
                        BalanceAmount = viewModel.Amount
                    };
                    _context.Add(balance);
                }
                else
                {
                    balance.BalanceAmount += viewModel.Amount;
                    balance.LastUpdated = DateTime.UtcNow;
                    _context.Update(balance);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Payment of {viewModel.Amount:C} recorded successfully for {student.FullName}!";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropDownLists();
            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payments
                .Include(p => p.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        public async Task<IActionResult> StudentBalance(string admissionNumber)
        {
            if (string.IsNullOrEmpty(admissionNumber))
            {
                return BadRequest();
            }

            var student = await _context.Students
                .Include(s => s.Balance)
                .Include(s => s.Payments)
                .Include(s => s.Deductions)
                .FirstOrDefaultAsync(s => s.AdmissionNumber == admissionNumber);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentInfo(string admissionNumber)
        {
            if (string.IsNullOrEmpty(admissionNumber))
            {
                return Json(new { success = false, message = "Admission number is required" });
            }

            var student = await _context.Students
                .Include(s => s.Balance)
                .FirstOrDefaultAsync(s => s.AdmissionNumber == admissionNumber);

            if (student == null)
            {
                return Json(new { success = false, message = "Student not found" });
            }

            return Json(new
            {
                success = true,
                studentName = student.FullName,
                currentBalance = student.Balance?.BalanceAmount ?? 0,
                currentClass = student.CurrentClass
            });
        }

        private async Task<decimal> CalculatePaymentAmount(string category, DateTime paymentDate)
        {
            var payable = await _context.Payables.FirstOrDefaultAsync(p => p.Category == category);
            if (payable == null)
            {
                return 0;
            }

            return payable.AmountPayable;
        }

        private async Task PopulateStudentInfo(PaymentViewModel viewModel)
        {
            var student = await _context.Students
                .Include(s => s.Balance)
                .FirstOrDefaultAsync(s => s.AdmissionNumber == viewModel.AdmissionNumber);

            if (student != null)
            {
                viewModel.StudentName = student.FullName;
                viewModel.CurrentBalance = student.Balance?.BalanceAmount ?? 0;
            }
        }

        private async Task PopulateDropDownLists()
        {
            var paymentCategories = await _context.Payables.Select(p => p.Category).ToListAsync();
            ViewBag.PaymentCategories = paymentCategories;

            ViewBag.PaymentMethods = new List<string> { "Cash", "Bank Transfer", "Cheque", "Mobile Money", "Card" };
        }
    }
}
