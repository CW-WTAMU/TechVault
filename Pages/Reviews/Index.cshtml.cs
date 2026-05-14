using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Models;

namespace TechVault.Pages_Reviews
{
    public class IndexModel : PageModel
    {
        private readonly TechVault.Data.AppDbContext _context;

        public IndexModel(TechVault.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Review> Review { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Review = await _context.Reviews
                .Include(r => r.Product).ToListAsync();
        }
    }
}
