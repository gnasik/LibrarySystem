using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Book
    {
        public Guid Id { get; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public int AgeRestriction { get; set; }
        public bool IsAvailable { get; private set; }

        public Book(string title, string author, int year, int ageRestriction)
        {
            Id = Guid.NewGuid();
            Title = title;
            Author = author;
            Year = year;
            AgeRestriction = ageRestriction;
            IsAvailable = true;
        }

        public void MarkAsBorrowed()
        {
            IsAvailable = false;
        }

        public void MarkAsReturned()
        {
            IsAvailable = true;
        }

        public override string ToString()
        {
            return $"\"{Title}\" ({Author}, {Year}) [{AgeRestriction}+]";
        }


    }
}
