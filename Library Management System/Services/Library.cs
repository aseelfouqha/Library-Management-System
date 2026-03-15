using Library_Management_System.Enums;
using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Services
{
    internal class Library
    {
        Book[] Books;
        Member[] Members;
        Transaction[] Transactions;

        int bookIndex = 0;
        int memberIndex = 0;
        int transactionIndex = 0;

        public static int TotalBorrowedBooks = 0;

        public Library(int bookSize, int memberSize, int transactionSize)
        {
            Books = new Book[bookSize];
            Members = new Member[memberSize];
            Transactions = new Transaction[transactionSize];
        }

        public void AddBook(Book book)
        {
            Books[bookIndex++] = book;
        }

        public void AddMember(Member member)
        {
            Members[memberIndex++] = member;
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member member = null;
            Book book = null;

            foreach (var m in Members)
                if (m != null && m.Id == memberId)
                    member = m;

            foreach (var b in Books)
                if (b != null && b.Id == bookId)
                    book = b;

            if (member == null || book == null)
            {
                Console.WriteLine("Member or Book not found");
                return;
            }

            if (book.IsBorrowed)
            {
                Console.WriteLine("Book already borrowed");
                return;
            }

            if (member.BorrowIndex >= member.GetMaxBorrowLimit())
            {
                Console.WriteLine("Borrow limit reached");
                return;
            }

            member.BorrowBook(book);
            book.IsBorrowed = true;

            TotalBorrowedBooks++;

            Transactions[transactionIndex++] =
                new Transaction(transactionIndex, book.Title, member.Name, TransactionType.Borrow);

            Console.WriteLine("Book Borrowed Successfully");
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member member = null;
            Book book = null;

            foreach (var m in Members)
                if (m != null && m.Id == memberId)
                    member = m;

            foreach (var b in Books)
                if (b != null && b.Id == bookId)
                    book = b;

            if (member == null || book == null)
            {
                Console.WriteLine("Member or Book not found");
                return;
            }

            member.ReturnBook(book);
            book.IsBorrowed = false;

            TotalBorrowedBooks--;

            double fine = member.CalculateFine(daysLate);

            if (fine > 0)
                Console.WriteLine($"Late Fine = {fine}");

            Transactions[transactionIndex++] =
                new Transaction(transactionIndex, book.Title, member.Name, TransactionType.Return);

            Console.WriteLine("Book Returned Successfully");
        }

        public void PrintTransactions()
        {
            Console.WriteLine("\n===== Transactions =====");

            foreach (var t in Transactions)
            {
                if (t != null)
                    t.Display();
            }
        }

    }
}
