#nullable disable

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace ItemApp.Models
{
    public class Item
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        
        [Range(0.01, double.MaxValue, ErrorMessage = "Weight must be greater than 0")]
        public double Weight { get; set; }
        
        public int? ParentId { get; set; }

        // Navigation properties
        [ForeignKey("ParentId")]
        public virtual Item Parent { get; set; }
        public virtual ICollection<Item> Children { get; set; } = new List<Item>();
    }
}
