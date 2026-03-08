using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management.Class
{
    public class Member
    {
        public int MemberId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string Address { get; set; }
        public DateTime CreateDate { get; set; }
        public string ImagePath { get; set; }

        public Member(string fullName, string email, string contact, string address, string imagePath = null)
        {
            FullName = fullName;
            Email = email;
            Contact = contact;
            Address = address;
            ImagePath = imagePath;  // Optional
        }

        public Member(string fullName, string email, string contact, string address)
        {
            FullName = fullName;
            Email = email;
            Contact = contact;
            Address = address;
            ImagePath = null;
        }
    }
}
