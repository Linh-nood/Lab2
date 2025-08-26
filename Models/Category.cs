using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementAsp.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; }

        // Navigation property - Danh sách sản phẩm thuộc danh mục này
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
