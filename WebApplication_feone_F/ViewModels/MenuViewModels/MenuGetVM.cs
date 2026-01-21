using System.ComponentModel.DataAnnotations;
using WebApplication_feone_F.Models;

namespace WebApplication_feone_F.ViewModels.MenuViewModels
{
    public class MenuGetVM
    {
        public int Id { get; set; }
        [Required,MaxLength(256),MinLength(3)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(1024), MinLength(3)]
        public string Description { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int Price { get; set; }
        public string CategoryName { get; set; } = string.Empty;
      
    }
}
