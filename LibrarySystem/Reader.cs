using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Reader : User
    {
        public string LibraryCardNumber { get; set; }
        public int MaxBooksAllowed { get; set; }
        public List<Book> BorrowedBooks { get; } = new List<Book>();


        public Reader(string firstName, string lastName, string email, int age, string phoneNumber, string cardNumber, int maxBooks = 3)
        : base(firstName, lastName, email, age, phoneNumber)
        {
            LibraryCardNumber = cardNumber;
            MaxBooksAllowed = maxBooks;
        }


        public bool CanBorrowBook(Book book, out string reason)
        {
            if (Status == UserStatus.Blocked)
            {
                reason = "Пользователь заблокирован и не может брать книги.";
                return false;
            }

            if (!book.IsAvailable)
            {
                reason = "Книга уже выдана другому читателю.";
                return false;
            }

            if (book.AgeRestriction >= 18 && !IsAdult)
            {
                reason = $"Книга имеет ограничение {book.AgeRestriction}+. Читателю меньше 18 лет.";
                return false;
            }

            if (BorrowedBooks.Count >= MaxBooksAllowed)
            {
                reason = $"Достигнут лимит книг ({MaxBooksAllowed} шт.). Верните предыдущие.";
                return false;
            }

            reason = "Книга может быть выдана.";
            return true;
        }

        public void TakeBook(Book book)
        {
            BorrowedBooks.Add(book);
            book.MarkAsBorrowed();
        }

        public void ReturnBook(Book book)
        {
            if (BorrowedBooks.Remove(book))
            {
                book.MarkAsReturned();
            }
        }

        public override string GetRole() => "Reader";

        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Билет: {LibraryCardNumber} | Взято книг: {BorrowedBooks.Count}/{MaxBooksAllowed}";
        }




    }
}
