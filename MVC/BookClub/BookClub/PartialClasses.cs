using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace BookClub.Models
{
    [Table("User")]
    [MetadataType(typeof(UserMetadata))]
    public partial class User
    {
        internal sealed class UserMetadata
        {
            [Required]
            public string UserName { get; set; }
            [Required]
            public string Password { get; set; }
            [Required]
            public string LastName { get; set; }
            [Required]
            public string FirstName { get; set; }
            [Required]
            public string Email { get; set; }
            [Required]
            public string Country { get; set; }

        }
    }

    
    [Table("Author")]
    [MetadataType(typeof(AuthorMetadata))]
    public partial class Author
    {
        internal sealed class AuthorMetadata
        {
            [Required]
            public string LastName { get; set; }
            [Required]
            public string FirstName { get; set; }

        }
    }


    [Table("Book")]
    [MetadataType(typeof(BookMetadata))]
    public partial class Book
    {
        internal sealed class BookMetadata
        {
            [Required]
            public string Title { get; set; }
            [Required]
            public string Description { get; set; }
            [Required]
            public string Genre { get; set; }

        }
    }

}