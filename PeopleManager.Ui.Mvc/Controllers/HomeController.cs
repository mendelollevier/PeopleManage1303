using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeopleManager.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class HomeController(PeopleManagerDbContext dbContext) : Controller
    {

        public async Task<IActionResult> Index()
        {
            var people = await dbContext.People.ToListAsync();
            return View(people);
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}
