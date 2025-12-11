using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dzbib.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BookId { get; set; }

        [Required, StringLength(150)]
        public string? Title { get; set; }

        [Required, StringLength(100)]
        public string? Author { get; set; }

        public int Year { get; set; }

        public bool Available { get; set; } = true;

        public int LibraryId { get; set; }
        public Library? Library { get; set; }

        public ICollection<Issue> Issues { get; set; } = new List<Issue>();
    }
}
