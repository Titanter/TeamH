using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BookClub.Models;

namespace BookClub.Controllers
{
    public class AuthController : Controller
    {
        // GET: Auth
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult Register()
        {
            User u = new User();
            return View(u);
        }
        [HttpPost]
        public ActionResult Register(User u)
        {
            using (BookClubEntities context = new BookClubEntities())
            {
                if (ModelState.IsValid)
                {
                    User user = new User()
                    {
                        UserName = u.UserName,
                        Password = u.Password,
                        LastName = u.LastName,
                        FirstName = u.FirstName,
                        Email = u.Email,
                        Country = u.Country
                    };
                    ViewBag.Test = context.Users.Count();
                    context.Users.Add(user);
                    context.SaveChanges();
                    ViewBag.Test2 = context.Users.Count();
                }
            }
            return View();
        }


    }
}