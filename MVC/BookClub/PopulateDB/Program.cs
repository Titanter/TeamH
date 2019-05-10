using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace PopulateDB
{
    class Program
    {
        static void Main(string[] args)
        {
            using( BookClubEntities db = new BookClubEntities())
            {
                db.Database.Connection.Open();
                Author a = new Author();
                a.FirstName = "f";
                a.LastName = "l";
                db.Authors.Add(a);
                db.SaveChanges();
            }
        }
    }
}
