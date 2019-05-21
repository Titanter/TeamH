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
        public static bool loggedIn = false;
        // GET: Auth
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(UserLogin u)
        {
            if (ModelState.IsValid)
            {
                using (BookClubEntities context = new BookClubEntities())
                {
                    bool valid = (from theuser in context.Users
                                where theuser.UserName.Equals(u.UserName)
                                && theuser.Password.Equals(u.Password)
                                select theuser).Count() > 0;
                    loggedIn = valid;
                }
            }
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(User u)
        {
            if (ModelState.IsValid)
            {
                using (BookClubEntities context = new BookClubEntities())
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
                    context.Users.Add(user);
                    context.SaveChanges();
                }
            }
            return View();
        }


    }
}