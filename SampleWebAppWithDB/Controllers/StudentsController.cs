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
        public IActionResult Index()
        {
            var studentslist = _context.Students.ToList();
            var students = studentslist.Select(x => new Models.Student
            {
                 FirstName = x.FirstName,
                 LastName = x.LastName,
                 Id = x.Id,
                 Age = DateTime.Now.Year - x.DOB.Year,
            }).ToList();
            return View(students);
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
                DOB = new DateTime(DateTime.Now.Year - student.Age,1,1),
                EmailAddress = string.Empty,
                HomeAddress = string.Empty,

            };
            _context.Students.Add(studentEntity);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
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
                FirstName=student.FirstName,
                LastName=student.LastName,
                Age = DateTime.Now.Year - student.DOB.Year,
                Id = student.Id,
            };
            return View(studentModel);
        }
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
                    _context.Update(new Entities.Student
                    {
                        FirstName = student.FirstName,
                        LastName = student.LastName,
                        DOB = new DateTime(DateTime.Now.Year - student.Age, 1, 1),
                        EmailAddress = string.Empty,
                        HomeAddress = string.Empty,
                        Id = student.Id
                    });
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
    }
}