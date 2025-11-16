using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using hmwk030525.Models;

namespace hmwk030525.Models
{
    public class SearchResultsViewModel
    {
        public List<Product> Products { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
    }
}