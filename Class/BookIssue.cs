using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management.Class
{
    public class BookIssue
    {
            public int IssueId { get; set; }
            public int MemberId { get; set; }
            public int BookId { get; set; }
            public DateTime IssueDate { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public string Contact { get; set; }
            public string Status { get; set; }
            public DateTime CreateDate { get; set; }

            public BookIssue(int memberId, int bookId, DateTime issueDate, DateTime dueDate, string contact, string status)
            {
                MemberId = memberId;
                BookId = bookId;
                IssueDate = issueDate;
                DueDate = dueDate;
                Contact = contact;
                Status = status;
                CreateDate = DateTime.Now;
            }
    }
}
