using System;

namespace Library_Management.Class
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public DateTime? PublisherDate { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Shelf { get; set; }
        public string ImagePath { get; set; }
        public int UserId { get; set; }

        public Book(string title, string author, DateTime? publisherDate, string category, int quantity, string shelf, string imagePath, int userId)
        {
            Title = title;
            Author = author;
            PublisherDate = publisherDate;
            Category = category;
            Quantity = quantity;
            Shelf = shelf;
            ImagePath = imagePath;
            UserId = userId;
        }

    }
}
