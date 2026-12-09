using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Book_Collection.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        public int username { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

        public string FileName { get; set; }
        public string SavePath { get; set; }
    }
}