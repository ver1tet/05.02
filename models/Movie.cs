using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;

namespace ConsoleApp25.models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Title { get; set; } = null!;

        public int ReleaseYear { get; set; }

        public string? Description { get; set; }

        public DateTime DateAdded { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
