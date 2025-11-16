using hmwk030525.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace hmwk030525.Controllers
{
    public class NorthwindController : Controller
    {
        // GET: Northwind
        public ActionResult SearchProducts()
        {
            return View();
        }
        public ActionResult SearchResults(int min = 0, int max = 126)
        {

            NorthwindManager mng = new NorthwindManager(Properties.Settings.Default.ConStr);
            SearchResultsViewModel vm = new SearchResultsViewModel
            {
               
                Products = mng.GetProductsByUnitsInStock(min, max),
                Min = min,
                Max = max
            };
            return View(vm);
        }
    }
}