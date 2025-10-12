using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Stanescu_Aurelia_Ramona_Lab2.Data;
using Stanescu_Aurelia_Ramona_Lab2.Models;

namespace Stanescu_Aurelia_Ramona_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Stanescu_Aurelia_Ramona_Lab2.Data.Stanescu_Aurelia_Ramona_Lab2Context _context;

        public CreateModel(Stanescu_Aurelia_Ramona_Lab2.Data.Stanescu_Aurelia_Ramona_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["PublisherID"] = new SelectList(_context.Publishers, "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(
                _context.Authors
                    .Select(a => new
                     {
                         a.ID,
                         FullName = a.FirstName + " " + a.LastName
                    }),
                "ID",
                "FullName"
               );
 
            return Page();
        }
       

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Books.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
