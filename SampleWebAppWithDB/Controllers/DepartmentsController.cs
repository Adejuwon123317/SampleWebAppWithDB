using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SampleWebAppWithDB.Data;
using System.Net;

namespace SampleWebAppWithDB.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly AppDbContext _context;
        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }
        public async Task <IActionResult> Index()
        {
            var departmentsEntities = await _context.Departments.ToListAsync();
            var departmentsModels = departmentsEntities.Select(x => new Models.Department
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();
            return View(departmentsModels);
        }
        //create get
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Models.Department department)
        {
            if(!ModelState.IsValid)
            {
                return View(department);
            }
            var departmentEntity = new Entities.Department
            {
                Name = department.Name,
            };
            _context.Departments.Add(departmentEntity);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        //Edit(get)
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var department = _context.Departments.Find(id);
            if (department == null)
            {
                return NotFound();
            }
            var departmentModel = new Models.Department
            {
                Id = department.Id,
                Name = department.Name
            };
            return View(departmentModel);
        }
        //edit(post)
        [HttpPost]
        public IActionResult Edit(int id, Models.Department department)
        {
            if (id != department.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    //map model to entity and update
                    _context.Update(new Entities.Department
                    {
                        Id = department.Id,
                        Name = department.Name
                    });
                    //save to the datbase 
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Departments.Any(x => x.Id == department.Id))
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
            return View(department);
        }
    }
}
