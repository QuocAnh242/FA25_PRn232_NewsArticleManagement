using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232_ASM2_FPTNEWS_AnhTHQ.Application.DTOs.Request
{
    public class UpdateNewsArticle
    {
        [StringLength(255, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 255 characters")]
        public string? NewsTitle { get; set; }

        [StringLength(10000, MinimumLength = 10, ErrorMessage = "Content must be between 10 and 10000 characters")]
        public string? NewsContent { get; set; }

        [StringLength(500)]
        public string? Headline { get; set; }

        [StringLength(255)]
        public string? NewsSource { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Category ID must be valid")]
        public int? CategoryId { get; set; }

        [RegularExpression("^(Draft|Published|Archived)$",
            ErrorMessage = "Status must be Draft, Published, or Archived")]
        public string? NewsStatus { get; set; }

        public int? UpdatedById { get; set; }

        public List<int>? TagIds { get; set; }

        public bool IsActive { get; set; }
    }
}
