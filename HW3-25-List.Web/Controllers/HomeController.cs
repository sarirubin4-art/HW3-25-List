using System.Diagnostics;
using HW2_25_List.Data;
using HW3_25_List.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace HW3_25_List.Web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=MyFirstDatabase;Integrated Security=true;TrustServerCertificate=true;";
        public IActionResult Index()
        {
            var db = new PeopleDB(_connectionString);
            var vm = new PeopleViewModel
            {
                People = db.GetPeople()
            };
            if (TempData["message"] != null)
            {
                vm.Message = (string)TempData["message"];
            }
            return View(vm);
        }

        public IActionResult AddPeople()
        {
            return View(); 
        }

        [HttpPost]
        public IActionResult AddPeople(List<Person> people)
        {
            PeopleDB db = new PeopleDB(_connectionString);
            db.AddPeople(people);
            TempData["message"] = "People added successfully!!";
            return Redirect("/home/index");
        }

        public IActionResult DeleteSelected(List<int> ids)
        {
            var db = new PeopleDB(_connectionString);
            db.DeleteMultiple(ids);
            TempData["message"] = "Deleted!!";
            return Redirect("/home/index");
        }
    }
}
