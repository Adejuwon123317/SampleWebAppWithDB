using Microsoft.AspNetCore.Mvc;
using SampleWebAppWithDB.Data;
using Microsoft.EntityFrameworkCore;

namespace SampleWebAppWithDB.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly AppDbContext _context;
        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var departmentsEntities = await _context.Departments.ToListAsync();
            var departmentModels = departmentsEntities.Select(d => new Models.Department
            {
                Id = d.Id,
                Name = d.Name
            }).ToList();
            return View(departmentModels);

        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Models.Department department)
        {
            if (!ModelState.IsValid)
            {
                return View(department);
            }
            var departmentEntity = new Entities.Department
            {
                Name = department.Name
            };
            _context.Departments.Add(departmentEntity);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // Edit(GET)
        public IActionResult Edit(int? id)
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


        // Edit(POST)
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
                    // Map Model to Entity & update
                    _context.Update(new Entities.Department
                    {
                        Id = department.Id,
                        Name = department.Name
                    });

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
