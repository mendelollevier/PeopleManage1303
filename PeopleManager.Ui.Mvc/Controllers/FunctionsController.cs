using Microsoft.AspNetCore.Mvc;
using PeopleManager.Model;
using PeopleManager.Services;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class FunctionsController(FunctionService functionService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var functions = await functionService.Find();
            return View(functions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm]Function function)
        {
            if (!ModelState.IsValid)
            {
                return View(function);
            }

            await functionService.Create(function);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id)
        {
            var function = await functionService.Get(id);
            return View(function);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, [FromForm]Function function)
        {
            if (!ModelState.IsValid)
            {
                return View(function);
            }

            await functionService.Update(id, function);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var function = await functionService.Get(id);
            return View(function);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await functionService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
