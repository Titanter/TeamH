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

        private const int resultsPerPage = 10;
        // GET: Home
        public ActionResult Index()
        {
            IEnumerable<Book> booksByRatingDesc;
            using (BookClubEntities context = new BookClubEntities())
            {
                booksByRatingDesc = (from book in context.Books
                                     select book)
                                    .OrderByDescending(b => (from review in b.Reviews select (int?)review.Rating).Average() ?? 0);
                foreach (Book b in booksByRatingDesc)
                {
                    b.Reviews = b.Reviews.ToList();
                }
                return View(booksByRatingDesc.ToList());
            }
        }

        public ActionResult BrowseBook(String sortType = "title", int sortMode = 0, int page = 0)
        {
            ViewBag.page = page;
            ViewBag.sortType = sortType;

            if (oldSortType.Equals(sortType))
            {
                sortMode = (sortMode + 1) % 2;
            }
            else
            {
                sortMode = 0;
            }
            oldSortType = sortType;
            ViewBag.sortMode = sortMode;


            IEnumerable<Book> books;
            using (BookClubEntities context = new BookClubEntities())
            {
                switch (sortType)
                {
                    case "title":
                        books = (from book in context.Books select book).OrderBy(b => b.Title);
                        break;
                    case "rating":
                        books = (from book in context.Books select book).OrderBy(b => (from review in b.Reviews select (int?)review.Rating).Average() ?? 0);
                        break;
                    default:
                        goto case ("title");
                }
                if(sortMode == 0)
                {
                    books = books.Reverse();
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