using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebApplication_feone_F.Context;
using WebApplication_feone_F.Helpers;
using WebApplication_feone_F.Models;
using WebApplication_feone_F.ViewModels.MenuViewModels;

namespace WebApplication_feone_F.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MenuController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderpath;

        public MenuController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderpath = Path.Combine(_environment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
        {
            var menus = await _context.Menus.Select(x => new MenuGetVM()
            {
                Id=x.Id,
                Name=x.Name,
                Description=x.Description,
                ImagePath=x.ImagePath,
                Price=x.Price,
                CategoryName=x.Category.Name
            }).ToListAsync();
            return View(menus);
           
        }

        public async Task<IActionResult> Create()
        {
            await _sendCategoryWithViewbag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(MenuCreateVM vm)
        {
            await _sendCategoryWithViewbag();

            if (!ModelState.IsValid)
                return View(vm);

            var existIsCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if (!existIsCategory)
            {
                ModelState.AddModelError("CategoryId", "bele category movcud deyil");
            }
            
            if (!vm.ImagePath.CheckSize(2))
            {
                ModelState.AddModelError("ImagePath", "sekil 2 mb dan cox olmamalidir");
                return View(vm);
            }
            if (!vm.ImagePath.CheckType("image")){
                ModelState.AddModelError("ImagePath", "yalniz sekil yukleye bilersiniz");
                return View(vm);

            }
            var uniqueFileName = await vm.ImagePath.FileUpload(_folderpath);

            Menu menu = new()
            {
                Name=vm.Name,
                Description=vm.Description,
                ImagePath=uniqueFileName,
                CategoryId=vm.CategoryId,
                Price=vm.Price
                
            };

            await _context.Menus.AddAsync(menu);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

       
        public async Task<IActionResult> Delete(int id)
        {
            await _sendCategoryWithViewbag();

            var findId = await _context.Menus.FindAsync(id);
            if (findId is null)
                return NotFound();


            _context.Menus.Remove(findId);

            var deletedImagePath = Path.Combine(_folderpath, findId.ImagePath);
            FileHelper.FileDelete(deletedImagePath);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Update(int id)
        {
            var product = await _context.Menus.FindAsync(id);
            if (product is null)
                return NotFound();

            MenuUpdateVM vm = new()
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
               
            };

            await _sendCategoryWithViewbag();
            return View(vm);
        }

        [HttpPost]

        public async Task<IActionResult> UpdateAsync(MenuUpdateVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);


            var isExistcategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);
            if (!isExistcategory)
            {
                ModelState.AddModelError("CategoryId", "This category is not found");
                return View(vm);
            }
            if (!vm.ImagePath?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("Image", "Image's maximum size must be 2 mb");
                return View(vm);
            }
            if (!vm.ImagePath?.CheckType("image") ?? false)
            {
                ModelState.AddModelError("Image", "You can upload file in only image format ");
                return View(vm);
            }

            var existProduct = await _context.Menus.FindAsync(vm.Id);
            if (existProduct is null)
                return BadRequest();



            existProduct.Name = vm.Name;
            existProduct.Description = vm.Description;
            existProduct.CategoryId = vm.CategoryId;
            existProduct.Price = vm.Price;

            if (vm.ImagePath is { })
            {
                string newImagePath = await vm.ImagePath.FileUpload(_folderpath);
                string oldImagePath = Path.Combine(_folderpath, existProduct.ImagePath);
                FileHelper.FileDelete(oldImagePath);
                existProduct.ImagePath = newImagePath;
            }

            _context.Menus.Update(existProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }


        private async Task _sendCategoryWithViewbag()
        {
            var categories = await _context.Categories.Select(x=>new SelectListItem()
            {
                Value=x.Id.ToString(),
                Text=x.Name
            }).ToListAsync();
            ViewBag.Categories = categories;
        }
    }
}
