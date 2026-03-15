using Library_Management_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    abstract class Member : IFineCalculator
    {
        public int Id;
        public string Name;
        public string Phone;

        public Book[] BorrowedBooks;
        public int BorrowIndex = 0;

        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
            BorrowedBooks = new Book[10];
        }

        public void BorrowBook(Book book)
        {
            BorrowedBooks[BorrowIndex++] = book;
        }

        public void ReturnBook(Book book)
        {
            for (int i = 0; i < BorrowIndex; i++)
            {
                if (BorrowedBooks[i] == book)
                {
                    BorrowedBooks[i] = null;
                }
            }
        }

        public abstract int GetMaxBorrowLimit();

        public double CalculateFine(int daysLate)
        {
            return daysLate * 0.5;
        }

        public static bool operator >(Member m1, Member m2)
        {
            return m1.BorrowIndex > m2.BorrowIndex;
        }

        public static bool operator <(Member m1, Member m2)
        {
            return m1.BorrowIndex < m2.BorrowIndex;
        }

        public static int operator +(Member m1, Member m2)
        {
            return m1.BorrowIndex + m2.BorrowIndex;
        }
    }
}
