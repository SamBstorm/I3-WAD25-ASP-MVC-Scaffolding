using ExoScaffolding.Models.Profile;
using Microsoft.AspNetCore.Mvc;

namespace ExoScaffolding.Controllers
{
    public class ProfileController : Controller
    {
        private static IEnumerable<EditForm> _profiles = [
            new EditForm()
                {
                    Id = 1,
                    FirstName = "Samuel",
                    LastName = "Legrain",
                    Description = "Formateur défini pour les cours de C# des WAD25",
                    ResidentialCity = "Charleroi",
                    SubscribedNewsLetter = false
                },
            new EditForm()
                {
                    Id = 2,
                    FirstName = "Aude",
                    LastName = "Beurive",
                    Description = "Formatrice définie pour les cours de Javascript des WEB25",
                    ResidentialCity = "Namur",
                    SubscribedNewsLetter = true
                }
            ];
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            EditForm model = _profiles.SingleOrDefault(p => p.Id == id);
            return View(model);
        }

        [HttpPost]
        public IActionResult Edit(int id, EditForm form)
        {
            try
            {
                if (!ModelState.IsValid) throw new InvalidOperationException("Le formulaire n'est pas valide.");
                //Sauvegarde en DB
                EditForm currentData = _profiles.SingleOrDefault(p => p.Id == id);
                currentData.FirstName = form.FirstName;
                currentData.LastName = form.LastName;
                currentData.Description = form.Description;
                currentData.ResidentialCity = form.ResidentialCity;
                currentData.SubscribedNewsLetter = form.SubscribedNewsLetter;
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                return View();
            }
        }
    }
}
