using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KitchenInventorySystem.Data;
using KitchenInventorySystem.Models;
using KitchenInventorySystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace KitchenInventorySystem.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, string currentFilter, int? pageNumber)
        {
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var students = from s in _context.Students
                          select s;

            if (!String.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.AdmissionNumber.Contains(searchString)
                                       || s.Surname.Contains(searchString)
                                       || s.FirstName.Contains(searchString)
                                       || s.LastName.Contains(searchString)
                                       || s.CurrentClass.Contains(searchString));
            }

            students = students.OrderBy(s => s.Surname).ThenBy(s => s.FirstName);

            int pageSize = 20;
            return View(await PaginatedList<Student>.CreateAsync(students.AsNoTracking(), pageNumber ?? 1, pageSize));
        }

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Balance)
                .Include(s => s.Payments)
                .Include(s => s.Deductions)
                .FirstOrDefaultAsync(m => m.AdmissionNumber == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        public IActionResult Create()
        {
            var viewModel = new StudentRegistrationViewModel();
            PopulateDropDownLists();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentRegistrationViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Students.AnyAsync(s => s.AdmissionNumber == viewModel.AdmissionNumber))
                {
                    ModelState.AddModelError("AdmissionNumber", "A student with this admission number already exists.");
                    PopulateDropDownLists();
                    return View(viewModel);
                }

                var student = new Student
                {
                    AdmissionNumber = viewModel.AdmissionNumber,
                    Surname = viewModel.Surname,
                    FirstName = viewModel.FirstName,
                    LastName = viewModel.LastName,
                    Gender = viewModel.Gender,
                    DateOfBirth = viewModel.DateOfBirth,
                    ClassAdmitted = viewModel.ClassAdmitted,
                    TermAdmitted = viewModel.TermAdmitted,
                    YearAdmitted = viewModel.YearAdmitted,
                    CurrentClass = viewModel.CurrentClass,
                    CurrentTerm = viewModel.CurrentTerm,
                    CurrentYear = viewModel.CurrentYear,
                    ContactNumber1 = viewModel.ContactNumber1,
                    ContactNumber2 = viewModel.ContactNumber2 ?? string.Empty,
                    SpecialDiet = viewModel.SpecialDiet
                };

                if (viewModel.PhotoFile != null && viewModel.PhotoFile.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await viewModel.PhotoFile.CopyToAsync(memoryStream);
                        student.Photo = memoryStream.ToArray();
                    }
                }

                _context.Add(student);

                var balance = new Balance
                {
                    AdmissionNumber = student.AdmissionNumber,
                    BalanceAmount = 0
                };
                _context.Add(balance);

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student registered successfully!";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists();
            return View(viewModel);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            var viewModel = new StudentRegistrationViewModel
            {
                AdmissionNumber = student.AdmissionNumber,
                Surname = student.Surname,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Gender = student.Gender,
                DateOfBirth = student.DateOfBirth,
                ClassAdmitted = student.ClassAdmitted,
                TermAdmitted = student.TermAdmitted,
                YearAdmitted = student.YearAdmitted,
                CurrentClass = student.CurrentClass,
                CurrentTerm = student.CurrentTerm,
                CurrentYear = student.CurrentYear,
                ContactNumber1 = student.ContactNumber1,
                ContactNumber2 = student.ContactNumber2,
                SpecialDiet = student.SpecialDiet
            };

            PopulateDropDownLists();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, StudentRegistrationViewModel viewModel)
        {
            if (id != viewModel.AdmissionNumber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var student = await _context.Students.FindAsync(id);
                    if (student == null)
                    {
                        return NotFound();
                    }

                    student.Surname = viewModel.Surname;
                    student.FirstName = viewModel.FirstName;
                    student.LastName = viewModel.LastName;
                    student.Gender = viewModel.Gender;
                    student.DateOfBirth = viewModel.DateOfBirth;
                    student.ClassAdmitted = viewModel.ClassAdmitted;
                    student.TermAdmitted = viewModel.TermAdmitted;
                    student.YearAdmitted = viewModel.YearAdmitted;
                    student.CurrentClass = viewModel.CurrentClass;
                    student.CurrentTerm = viewModel.CurrentTerm;
                    student.CurrentYear = viewModel.CurrentYear;
                    student.ContactNumber1 = viewModel.ContactNumber1;
                    student.ContactNumber2 = viewModel.ContactNumber2 ?? string.Empty;
                    student.SpecialDiet = viewModel.SpecialDiet;
                    student.ModifiedDate = DateTime.UtcNow;

                    if (viewModel.PhotoFile != null && viewModel.PhotoFile.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await viewModel.PhotoFile.CopyToAsync(memoryStream);
                            student.Photo = memoryStream.ToArray();
                        }
                    }

                    _context.Update(student);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Student updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(viewModel.AdmissionNumber))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists();
            return View(viewModel);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Balance)
                .FirstOrDefaultAsync(m => m.AdmissionNumber == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Student deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Photo(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null || student.Photo == null)
            {
                return NotFound();
            }

            return File(student.Photo, "image/jpeg");
        }

        private bool StudentExists(string id)
        {
            return _context.Students.Any(e => e.AdmissionNumber == id);
        }

        private void PopulateDropDownLists()
        {
            var classes = _context.Classes.Where(c => c.IsActive).Select(c => c.ClassName).ToList();
            ViewBag.Classes = classes;

            ViewBag.Terms = new List<string> { "Term 1", "Term 2", "Term 3" };
            ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 10, 20).Select(y => y.ToString()).ToList();
            ViewBag.Genders = new List<string> { "Male", "Female" };
        }
    }

}
