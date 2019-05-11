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
            IEnumerable<Author> authors = (from author in booksXml.Descendants("book").Descendants("author")
                                           select new Author()
                                          {
                                              LastName = author.Attribute("lastName")?.Value,
                                              FirstName = author.Attribute("firstName")?.Value
                                          });
            authors = authors.Distinct();
            IEnumerable<Book> books = from book in booksXml.Descendants("book")
                                      select new Book()
                                      {
                                          Title = book.Element("title").Value,
                                          Description = book.Element("description").Value,
                                          Genre = book.Element("genre").Value
                                      };
            foreach (var b in authors)
            {
                Console.Write(b.AuthorId);
                Console.Write(b.FirstName);
                Console.WriteLine(b.LastName);
            }

            
            using( BookClubEntities1 db = new BookClubEntities1())
            {
                db.Database.Connection.Open();
                Console.WriteLine("t1" + db.Authors.Count());
                db.Database.ExecuteSqlCommand("DELETE FROM [Author]");
                Console.WriteLine("t2" + db.Authors.Count());
                foreach (Author a in authors)
                {
                    db.Authors.Add(a);
                }
                db.SaveChanges();
            }
        }
    }
}
