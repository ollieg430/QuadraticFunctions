using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quadratic_Functions.Models;
using System;

namespace Quadratic_Functions.Controllers
{
    public class TermsController : Controller
    {
        public TermsController(DatabaseContext dbContext)
        {
            DbContext = dbContext;
        }

        public DatabaseContext DbContext { get; }

        public async Task<IActionResult> Terms()
        {
            var theTerms = await DbContext.TermAndDefinition.ToListAsync();
            return View();
        }


    }
}
