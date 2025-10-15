using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace _225051876_MIDTERN.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        public string Description { get; set; }
        public string TimeNeeded { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string Ingredients { get; set; }

        [Required]
        [DataType(DataType.MultilineText)]
        public string Steps { get; set; }

        public string ImageUrl { get; set; }

        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }
    }
}