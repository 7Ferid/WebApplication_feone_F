using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Threading.Tasks;
using WebApplication_feone_F.Context;
using WebApplication_feone_F.ViewModels.MenuViewModels;


namespace WebApplication_feone_F.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
      public async Task<IActionResult> Index()
        {
            var menus = await _context.Menus.Select(x => new MenuGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImagePath = x.ImagePath,
                Price = x.Price,
                CategoryName = x.Category.Name
            }).ToListAsync();
            return View(menus);

        }
    }
}
