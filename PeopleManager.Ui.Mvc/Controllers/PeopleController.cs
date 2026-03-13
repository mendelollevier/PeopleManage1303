using JetBrains.Annotations;
using Microsoft.AspNetCore.Mvc;
using PeopleManager.Model;
using PeopleManager.Services;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(
        PersonService personService,
        FunctionService functionService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var people = await personService.Find();
            return View(people);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return await CreateEditView("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm]Person person)
        {
            if (!ModelState.IsValid)
            {
                return await CreateEditView("Create", person);
            }

            await personService.Create(person);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var person = await personService.Get(id);

            return await CreateEditView("Edit", person);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, [FromForm]Person person)
        {
            if (!ModelState.IsValid)
            {
                return await CreateEditView("Edit", person);
            }

            await personService.Update(id, person);

            return RedirectToAction("Index");
        }

        [AspMvcView]
        private async Task<IActionResult> CreateEditView([AspMvcView]string viewName, Person? person = null)
        {
            var functions = await functionService.Find();
            ViewBag.Functions = functions;
            return View(viewName, person);
        }

        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var person = await personService.Get(id);
            return View(person);
        }

        [HttpPost("[controller]/Delete/{id:int?}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await personService.Delete(id);

            return RedirectToAction("Index");
        }
    }
}
