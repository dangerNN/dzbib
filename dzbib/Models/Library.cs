using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dzbib.Models
{
    public class Library
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LibraryId { get; set; }

        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Required, StringLength(200)]
        public string? Address { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
