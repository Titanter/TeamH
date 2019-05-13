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


        public ActionResult AddBook(string title, string desc, string genre)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                Book book = new Book()
                {
                    BookId = 0, //find way to add new id
                    Title = title,
                    Description = desc,
                    Genre =  genre
                };

                //add author validation

                context.Books.Add(book);
                context.SaveChanges();

            }
            return View();
        }

        //[HttpPost]?
        public ActionResult AddAuthor(string LastName, string FirstName)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                Author author = new Author()
                {
                    AuthorId = 0, //find way to add new id
                    LastName = LastName,
                    FirstName = FirstName
                };

                //add validation

                context.Authors.Add(author);
                context.SaveChanges();

            }
            return View();
        }
    }
}