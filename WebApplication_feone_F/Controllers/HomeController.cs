using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace WebApplication_feone_F.Controllers
{
    public class HomeController : Controller
    {
      public IActionResult Index()
        {
            return View();
        }
    }
}
