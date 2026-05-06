using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BooksTomko.Models
{
    public class Book
    {
        [Key]
        public int BookID { get; set; }
        [DisplayName("Book Title")]
        public string Description { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public decimal Price { get; set; }
        public string? ImgUrl { get; set; }
        public int CategoryID { get; set; }
        [ForeignKey("CategoryID")]
        public Category? category { get; set; }

     

    }
}
