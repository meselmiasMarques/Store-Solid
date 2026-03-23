using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Models
{
    [Table("Category")]
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters.")]
        [Column(TypeName = "nvarchar(100)")]
        [MinLength(3, ErrorMessage = "Category name must be at least 2 characters long.")]
        public string Name { get; set; } = string.Empty;

        // Navigation property for related products
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}