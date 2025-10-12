using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Stanescu_Aurelia_Ramona_Lab2.Data;
using Stanescu_Aurelia_Ramona_Lab2.Models;

namespace Stanescu_Aurelia_Ramona_Lab2.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly Stanescu_Aurelia_Ramona_Lab2.Data.Stanescu_Aurelia_Ramona_Lab2Context _context;

        public EditModel(Stanescu_Aurelia_Ramona_Lab2.Data.Stanescu_Aurelia_Ramona_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Books
                .Include(b=>b.Author)
                .Include(b=>b.Publisher)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }
            ViewData["PublisherID"] = new SelectList(_context.Publishers, "ID", "PublisherName", Book.PublisherID);
            ViewData["AuthorID"] = new SelectList(
                _context.Authors
                 .Select(a => new
             {
                   a.ID,
                   FullName = a.FirstName + " " + a.LastName
             }),
             "ID",
             "FullName",
             Book.AuthorID
             );
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Books.Any(e => e.ID == Book.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool BookExists(int id)
        {
            return _context.Books.Any(e => e.ID == id);
        }
    }
}
