using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Librarian : User
    {
        public string EmployeeNumber { get; set; }
        public decimal Salary { get; private set; }
        public int IssuedBooksCount { get; private set; }


        public Librarian(string firstName, string lastName, string email, int age, string phoneNumber, string employeeNumber, decimal salary)
        : base(firstName, lastName, email, age, phoneNumber)
        {
            EmployeeNumber = employeeNumber;
            Salary = salary;
            IssuedBooksCount = 0;
        }


        public void UpdateSalary(decimal newSalary)
        {
            if (newSalary <= 0)
                throw new ArgumentException("Зарплата должна быть больше нуля.");
            Salary = newSalary;
        }


        public bool IssueBook(Reader reader, Book book)
        {
            if (!reader.CanBorrowBook(book, out string reason))
            {
                Console.WriteLine($"[ОТКАЗ ВЫДАЧИ]: {reason}");
                return false;
            }

            reader.TakeBook(book);
            IssuedBooksCount++;
            Console.WriteLine($"[УСПЕХ]: Книга \"{book.Title}\" выдана читателю {reader.FirstName}.");
            return true;
        }


        public void AcceptReturnedBook(Reader reader, Book book)
        {
            reader.ReturnBook(book);
            Console.WriteLine($"[ВОЗВРАТ]: Книга \"{book.Title}\" принята обратно.");
        }

        public override string GetRole() => "Librarian";


        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Табельный №: {EmployeeNumber} | Зарплата: {Salary} руб. | Выдано книг: {IssuedBooksCount}";
        }


    }
}
