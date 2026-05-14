using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Models;

namespace TechVault.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Product> Products { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string SearchString { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; } = "";

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public async Task OnGetAsync()
        {
            var query = _context.Products.AsQueryable();

            // SEARCH
            if (!string.IsNullOrEmpty(SearchString))
            {
                query = query.Where(p =>
                    p.Name.Contains(SearchString) ||
                    p.Category.Contains(SearchString));
            }

            // SORT
            switch (SortOrder)
            {
                case "name_desc":
                    query = query.OrderByDescending(p => p.Name);
                    break;

                case "price_asc":
                    query = query.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    query = query.OrderByDescending(p => p.Price);
                    break;

                default:
                    query = query.OrderBy(p => p.Name);
                    break;
            }

            // PAGING
            int pageSize = 10;

            int totalRecords = await query.CountAsync();

            TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            Products = await query
                .Skip((CurrentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}