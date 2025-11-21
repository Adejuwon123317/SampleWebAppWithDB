using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SampleWebAppWithDB.Data;

namespace SampleWebAppWithDB.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        public StudentsController(AppDbContext context)
        {
            _context = context;
        }
        //index(Get) 
        public async Task<IActionResult> Index( string searchTerm, int? minAge, int? maxAge)
        {
            var query = _context.Students.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(s =>
                    s.FirstName.ToLower().Contains(searchTerm) ||
                    s.LastName.ToLower().Contains(searchTerm));
            }

            var year1 = DateTime.Now.Year - (minAge ?? 0); 
            var year2 = DateTime.Now.Year - (maxAge ?? 0);

            if (minAge.HasValue)
                query = query.Where(s => s.DOB >= new DateTime(year1, 1, 1));

            if (maxAge.HasValue)
                query = query.Where(s => s.DOB <= new DateTime (year2,1,1));

            ViewBag.SearchTerm = searchTerm;
            ViewBag.MinAge = minAge;
            ViewBag.MaxAge = maxAge;

            return View(await query.Select(X => new Models.Student
            {
                FirstName = X.FirstName,
                LastName = X.LastName,
                Age = DateTime.Now.Year - X.DOB.Year,
                Id = X.Id
            }).ToListAsync());
       }
        //create(get)
        public IActionResult Create()
        {
            return View();
        }
        //create(Post)
        [HttpPost]
        public IActionResult Create(SampleWebAppWithDB.Models.Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            var studentEntity = new Entities.Student
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                DOB = new DateTime(DateTime.Now.Year - student.Age, 1, 1),
                EmailAddress = string.Empty,
                HomeAddress = string.Empty,

            };
            _context.Students.Add(studentEntity);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        //Edit(Get)
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            var studentModel = new Models.Student
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                Age = DateTime.Now.Year - student.DOB.Year,
                Id = student.Id,
            };
            return View(studentModel);
        }
        //Edit(Post)
        [HttpPost]
        public IActionResult Edit(int id, Models.Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    //map Model to Entity & update
                    _context.Update(new Entities.Student
                    {
                        FirstName = student.FirstName,
                        LastName = student.LastName,
                        DOB = new DateTime(DateTime.Now.Year - student.Age, 1, 1),
                        EmailAddress = string.Empty,
                        HomeAddress = string.Empty,
                        Id = student.Id
                    });
                    //Save to DB
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Students.Any(x => x.Id == student.Id))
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
            return View(student);
        }
        //Delete(Get)
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            var studentModel = new Models.Student
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                Age = DateTime.Now.Year - student.DOB.Year,
                Id = student.Id,
            };
            return View(studentModel);
        }
        //Delete(Post)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return NotFound();
            }
            _context.Students.Remove(student);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
