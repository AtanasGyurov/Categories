using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Categories.Models
{
    public class Product
    {
        public int Id { get; set; }

        
        public string Name { get; set; } = string.Empty;

       
        public int IdCategory { get; set; }

        
        public Category? Category { get; set; }
    }
}
