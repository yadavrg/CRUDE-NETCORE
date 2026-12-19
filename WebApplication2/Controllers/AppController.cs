using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication2.Controllers
{
    public class AppController : Controller
    {
        public IActionResult AppCreate()
        {
            return View();
        }

        public IActionResult FormGroupCreate()
        {
            return View();
        }

    }
}