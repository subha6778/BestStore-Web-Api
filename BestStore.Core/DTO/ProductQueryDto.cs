using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceContracts.DTO
{
    public class ProductQueryDto
    {
        public string? Search { get; set; }
        public string? Category { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public string? Sort { get; set; }
        public string? Order { get; set; }
        public int Page { get; set; } = 1;
    }
}
