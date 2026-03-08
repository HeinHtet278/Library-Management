using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library_Management.Class;
using Library_Management.dbconnection;
using MySql.Data.MySqlClient;

namespace Library_Management.Repository
{
    public class BookRepository
    {
        public DataTable GetAllBooks()
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = @"
                SELECT 
                    bookId, title, author, publisherDate, category, quantity, shelf, imagePath, user_id, createDate
                FROM books
                ORDER BY bookId DESC;";

            using MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public int AddBook(Book book)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = @"
                INSERT INTO books
                (title, author, publisherDate, category, quantity, shelf, imagePath, user_id)
                VALUES
                (@title, @author, @publisherDate, @category, @quantity, @shelf, @imagePath, @user_id);";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@title", book.Title);
            cmd.Parameters.AddWithValue("@author", book.Author);
            cmd.Parameters.AddWithValue("@publisherDate", (object)book.PublisherDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@category", string.IsNullOrWhiteSpace(book.Category) ? (object)DBNull.Value : book.Category);
            cmd.Parameters.AddWithValue("@quantity", book.Quantity);
            cmd.Parameters.AddWithValue("@shelf", string.IsNullOrWhiteSpace(book.Shelf) ? (object)DBNull.Value : book.Shelf);
            cmd.Parameters.AddWithValue("@imagePath", book.ImagePath);
            cmd.Parameters.AddWithValue("@user_id", book.UserId);

            return cmd.ExecuteNonQuery();
        }

        public int UpdateBook(Book book)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = @"
                UPDATE books
                SET title=@title,
                    author=@author,
                    publisherDate=@publisherDate,
                    category=@category,
                    quantity=@quantity,
                    shelf=@shelf,
                    imagePath=@imagePath
                WHERE bookId=@bookId;";

            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@title", book.Title);
            cmd.Parameters.AddWithValue("@author", book.Author);
            cmd.Parameters.AddWithValue("@publisherDate", (object)book.PublisherDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@category", string.IsNullOrWhiteSpace(book.Category) ? (object)DBNull.Value : book.Category);
            cmd.Parameters.AddWithValue("@quantity", book.Quantity);
            cmd.Parameters.AddWithValue("@shelf", string.IsNullOrWhiteSpace(book.Shelf) ? (object)DBNull.Value : book.Shelf);
            cmd.Parameters.AddWithValue("@imagePath", book.ImagePath);
            cmd.Parameters.AddWithValue("@bookId", book.BookId);

            return cmd.ExecuteNonQuery();
        }

        public int DeleteBook(int bookId)
        {
            using MySqlConnection conn = Dbconnection.GetConnection();
            conn.Open();

            string sql = "DELETE FROM books WHERE bookId=@id;";
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", bookId);

            return cmd.ExecuteNonQuery();
        }
    }
}