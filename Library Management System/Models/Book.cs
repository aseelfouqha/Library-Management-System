using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal class Book
    {
        public int Id;
        public string Title;
        public string Author;
        public double Price;
        public bool IsBorrowed;

        public Book(int id, string title, string author, double price)
        {
            Id = id;
            Title = title;
            Author = author;
            Price = price;
            IsBorrowed = false;
        }

        public void Display()
        {
            Console.WriteLine($"ID: {Id}, Title: {Title}, Author: {Author}, Price: {Price}, Borrowed: {IsBorrowed}");
        }

    }
}
