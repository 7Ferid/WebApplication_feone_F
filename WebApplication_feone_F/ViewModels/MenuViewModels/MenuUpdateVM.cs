using System.ComponentModel.DataAnnotations;

namespace WebApplication_feone_F.ViewModels.MenuViewModels
{
    public class MenuUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256), MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        public IFormFile? ImagePath { get; set; }
        public int Price { get; set; }
        public int CategoryId { get; set; }
    }
}
