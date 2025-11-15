using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sandor_Denisa_Lab2.Data;
using Sandor_Denisa_Lab2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sandor_Denisa_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Sandor_Denisa_Lab2.Data.Sandor_Denisa_Lab2Context _context;

        public CreateModel(Sandor_Denisa_Lab2.Data.Sandor_Denisa_Lab2Context context)
        {
            _context = context;
        }

        private void PopulateSelectLists()
        {
            ViewData["PublisherID"] = new SelectList(_context.Publisher.ToList(), "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(
                _context.Author
                        .Select(a => new { a.ID, FullName = (a.FirstName ?? "") + " " + (a.LastName ?? "") })
                        .ToList(),
                "ID",
                "FullName");
        }

        public IActionResult OnGet()
        {
            var book = new Book();
            book.BookCategories = new List<BookCategory>();
            PopulateAssignedCategoryData(_context, book);
            PopulateSelectLists();
            return Page();
        }

        [BindProperty]
        public Book Book { get; set; } = default!;


        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            var newBook = new Book();
            if (selectedCategories != null)
            {
                newBook.BookCategories = new List<BookCategory>();
                foreach (var cat in selectedCategories)
                {
                    var catToAdd = new BookCategory
                    {
                        CategoryID = int.Parse(cat)
                    };
                    newBook.BookCategories.Add(catToAdd);
                }
            }
            Book.BookCategories = newBook.BookCategories;
            if (!ModelState.IsValid)
            {
                PopulateSelectLists();
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");

        }
    }
}
