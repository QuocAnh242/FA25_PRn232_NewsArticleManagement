using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request
{
    public class CreateNewsArticle
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(255, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 255 characters")]
        public string NewsTitle { get; set; } = null!;

        [Required(ErrorMessage = "Content is required")]
        [StringLength(10000, MinimumLength = 10, ErrorMessage = "Content must be between 10 and 10000 characters")]
        public string NewsContent { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Headline cannot exceed 500 characters")]
        public string? Headline { get; set; }

        [StringLength(255, ErrorMessage = "Source cannot exceed 255 characters")]
        public string? NewsSource { get; set; }

        [Required(ErrorMessage = "Category ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be a positive number")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("^(Draft|Published|Archived)$",
            ErrorMessage = "Status must be Draft, Published, or Archived")]
        public string NewsStatus { get; set; } = null!;

        [Range(0, int.MaxValue, ErrorMessage = "Author ID must be a non-negative number")]
        public int CreatedById { get; set; }

        public List<int> TagIds { get; set; } = new();

        public bool IsActive { get; set; }
    }
}
