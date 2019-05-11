using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using PopulateDB;
namespace PopulateDB
{
    class Program
    {
        static void Main(string[] args)
        {
            XElement booksXml = XElement.Load("books.xml");
            XElement ratingsXml = XElement.Load("ratings.xml");
            IEnumerable<Author> authors = (from author in booksXml.Descendants("book").Descendants("author")
                                           select new Author()
                                           {
                                               LastName = author.Attribute("lastName")?.Value,
                                               FirstName = (author.Attribute("firstName")?.Value)
                                           });
            //Tolkien is there twice, need to fix
            //authors = authors.GroupBy(x => new { x.AuthorId, x.LastName, x.FirstName }).First();
            List<Book> books = new List<Book>();
            var bookInfo = from book in booksXml.Descendants("book")
                           select new
                           {
                               Title = book.Element("title").Value,
                               Description = book.Element("description").Value,
                               Genre = book.Element("genre").Value,
                               LastName = book.Descendants("author").First().Attribute("lastName")?.Value,
                               FirstName = book.Descendants("author").First().Attribute("firstName")?.Value
                           };


            foreach (var b in bookInfo)
            {
                Book book = new Book()
                {
                    Title = b.Title,
                    Description = b.Description,
                    Genre = b.Genre
                };
                books.Add(book);
                Author auth = authors.Where(a => a.FirstName == b.FirstName && a.LastName == b.LastName).First();
                auth.Books.Add(book);
                Console.WriteLine(auth.Books.Count());
            }

            foreach(Author r in authors)
            {
                Console.WriteLine(r.FirstName + ' ' + r.Books.Count());
            }
            List<User> users = (from user in ratingsXml.Descendants("user")
                                      select new User()
                                      {
                                          UserName = user.Attribute("userId").Value,
                                          Password = user.Attribute("userId").Value,
                                          FirstName = user.Attribute("userId").Value,
                                          Country = "CAN",
                                          LastName = user.Attribute("lastName").Value
                                      }).ToList();
            IEnumerable<Review> reviews = from review in ratingsXml.Descendants("user").Descendants("review")
                                          select new Review()
                                          {
                                              Username = review.Parent.Attribute("userId").Value,
                                              BookId = Int32.Parse(review.Attribute("bookId").Value),
                                              Rating = Int32.Parse(review.Attribute("rating").Value),
                                          };
 

            
            using( BookClubEntities1 db = new BookClubEntities1())
            {
                db.Database.Connection.Open();
                db.Database.ExecuteSqlCommand("DELETE FROM [Author]");
                db.Database.ExecuteSqlCommand("DBCC CHECKIDENT ('[Author]', RESEED, 0)");
                db.Database.ExecuteSqlCommand("DELETE FROM [Book]");
                db.Database.ExecuteSqlCommand("DBCC CHECKIDENT ('[Book]', RESEED, 0)");
                db.Database.ExecuteSqlCommand("DELETE FROM [User]");
                db.Database.ExecuteSqlCommand("DELETE FROM [Review]");
                db.Database.ExecuteSqlCommand("DBCC CHECKIDENT ('[Review]', RESEED, 0)");
                foreach (Author a in authors)
                {
                    db.Authors.Add(a);
                }
                foreach (Book b in books)
                {
                    db.Books.Add(b);
                }
                foreach (User u in users)
                {
                    db.Users.Add(u);
                }
                foreach (Review r in reviews)
                {
                    db.Reviews.Add(r);
                }
                db.SaveChanges();
            }
        }
    }
}
