using marklistmodel.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;


namespace marklistmodel.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<student> students = new List<student>()
            {
            new student
            {
            id =1, name ="anu", marks =50 },
            new student { id = 2, name ="manu", marks =90}
            };
            return View(students);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
