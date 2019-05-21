using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookClub.Models;
namespace BookClub.Controllers
{
    public class DBController : Controller
    {
        // GET: DB
        public ActionResult BookInfo(int id)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                Book book = (from b in context.Books
                             where b.BookId == id
                             select b).FirstOrDefault();
                ViewBag.Test = book.Title;
                book.Reviews = book.Reviews.ToList();
                book.Authors = book.Authors.ToList();

                return View(book);
            }
        }
        public ActionResult AuthorInfo(int id)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                Author author = (from a in context.Authors
                             where a.AuthorId == id
                             select a).FirstOrDefault();

                author.Books = author.Books.OrderBy(b => b.Title).ToList();

                return View(author);
            }
        }
        
        public ActionResult AddBook()
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                IEnumerable<String> authors = (from author in context.Authors
                                         select author.FirstName + " " + author.LastName).ToList();
                ViewBag.authors = authors;
                IEnumerable<int> authorIds = (from author in context.Authors
                                              select author.AuthorId).ToList();
                ViewBag.authorIds = authorIds;
                return View();
            }
        }

        [HttpPost]
        public ActionResult AddBook(Book b)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                IEnumerable<String> authors = (from author in context.Authors
                                               select author.FirstName + " " + author.LastName).ToList();
                ViewBag.authors = authors;
                IEnumerable<int> authorIds = (from author in context.Authors
                                             select author.AuthorId).ToList();
                ViewBag.authorIds = authorIds;
                IEnumerable<String> ids = this.Request.Form["Authors"].Split(',');
                List<Author> bookAuthors = (from author in context.Authors
                                                 where ids.Contains(author.AuthorId.ToString())
                                           select author).ToList();
                Book book = new Book()
                {
                    Title = b.Title,
                    Description = b.Description,
                    Genre = b.Genre,
                    Authors = bookAuthors
                };
                
                //add author validation

                context.Books.Add(book);
                context.SaveChanges();

            }
            return View();
        }

        public ActionResult AddAuthor()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddAuthor(Author a)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                Author author = new Author()
                {
                    LastName = a.LastName,
                    FirstName = a.FirstName
                };

                bool match = false;

                foreach(Author aut in context.Authors)
                {
                    if (aut.Equals(author))
                    {
                        match = true;
                    }
                }

                if(match == false)
                {
                    context.Authors.Add(author);
                    context.SaveChanges();
                }
                else
                {
                    
                }

            }
            return View();
        }

        public ActionResult GiveReview()
        {
                return View();
        }

        [HttpPost]
        public ActionResult GiveReview(int id, Review r)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                Review review = new Review()
                {
                    BookId = id,
                    Username = r.Username,
                    Rating = r.Rating,
                };

                context.Reviews.Add(review);
                context.SaveChanges();

                return View();
            }
        }







    }
}