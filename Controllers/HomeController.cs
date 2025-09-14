using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Chicken_Hatchery.Models;

namespace Chicken_Hatchery.Controllers
{
    public class HomeController : Controller
    {
        DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext db = new DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext();


        public IActionResult Index()
        {
            var han = db.ChickenCycle.ToList();
            return View(han);
        }
    }
}
