using BookClub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BookClub.Controllers
{
    public class HomeController : Controller
    {
        private static string oldSortType = "none";
        private static int sortMode = 0;

        private const int resultsPerPage = 10;
        // GET: Home
        public ActionResult Index()
        {
            IEnumerable<Book> booksByRatingDesc;
            using (BookClubEntities context = new BookClubEntities())
            {
                booksByRatingDesc = (from book in context.Books
                                     select book)
                                    .OrderBy(b => (from review in b.Reviews select review.Rating).Average());
                return View(booksByRatingDesc.ToList());
            }
        }

        public ActionResult BrowseBook(String sorttype, int page)
        {
            if (page == null)
            {
                return RedirectToActionPermanent("BrowseBook", new { sorttype, page = 0 });
            }
            else if (sorttype == null)
            {
                return RedirectToActionPermanent("BrowseBook", new { sorttype = "title_asc", page });
            }

            if (oldSortType.Equals(sorttype.Split('_')[0]))
            {
                sortMode = (sortMode + 1) % 2;
            }
            else
            {
                sortMode = 0;
            }
            oldSortType = sorttype.Split('_')[0];
            ViewBag.SortMode = sortMode;
            //ViewBag.Test = oldSortType.Equals(sorttype.Split('_')[0]);


            IEnumerable<Book> books;
            using (BookClubEntities context = new BookClubEntities())
            {
                switch (sorttype)
                {
                    case "title_desc":
                        books = (from book in context.Books select book).OrderByDescending(b => b.Title);
                        break;
                    case "title_asc":
                        books = (from book in context.Books select book).OrderBy(b => b.Title);
                        break;
                    case "rating_desc":
                        books = (from book in context.Books select book).OrderByDescending(b => (from review in b.Reviews select review.Rating).Average());
                        break;
                    case "rating_asc":
                        books = (from book in context.Books select book).OrderBy(b => (from review in b.Reviews select review.Rating).Average());
                        break;
                    default:
                        goto case ("title_asc");
                }
                ViewBag.TotalEntries = books.Count();
                books = books.Skip(page * resultsPerPage).Take(resultsPerPage);

                foreach (Book b in books)
                {
                    b.Reviews = b.Reviews.ToList();
                }
                return View(books.ToList());
            }
        }
    }
}