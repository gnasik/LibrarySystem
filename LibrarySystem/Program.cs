// See https://aka.ms/new-console-template for more information
using System;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ТЕСТИРОВАНИЕ АРХИТЕКТУРЫ СИСТЕМЫ БИБЛИОТЕКИ");

            Administrator admin = new Administrator("Алиса", "Босс", "admin@library.ru", 35, "+79001112233", accessLevel: 5);
            Librarian librarian = new Librarian("Мария", "Иванова", "maria@library.ru", 40, "+79002223344", "LIB-001", 45000);

            Reader youngReader = new Reader("Денис", "Подростков", "denis@mail.ru", 15, "+79003334455", "CARD-101", maxBooks: 2);


            Book fairyTale = new Book("Сказка о царе Салтане", "А.С. Пушкин", 1831, ageRestriction: 0);
            Book adultBook = new Book("Программирование на C# для профи", "Джеффри Рихтер", 2022, ageRestriction: 18);



            Console.WriteLine("--- Список зарегистрированных пользователей ---");
            Console.WriteLine(admin.GetInfo());
            Console.WriteLine(librarian.GetInfo());
            Console.WriteLine(youngReader.GetInfo());
            Console.WriteLine();


            Console.WriteLine("--- Тест 1: Попытка взять книгу 18+ подростком ---");
            librarian.IssueBook(youngReader, adultBook);


            Console.WriteLine("\n--- Тест 2: Выдача разрешенной книги ---");
            librarian.IssueBook(youngReader, fairyTale);


            Console.WriteLine("\n--- Тест 3: Выдача той же самой книги повторно ---");
            librarian.IssueBook(youngReader, fairyTale);


            Console.WriteLine("\n--- Тест 4: Блокировка читателя ---");
            admin.BlockUser(youngReader);
            Book book3 = new Book("Приключения Незнайки", "Н. Носов", 1954, 0);
            librarian.IssueBook(youngReader, book3);


            Console.WriteLine("\n--- Тест 5: Попытка самоблокировки администратора ---");
            try
            {
                admin.BlockUser(admin);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ЗАЩИТА СРАБОТАЛА]: {ex.Message}");
            }

            Console.WriteLine("\n=== ТЕСТЫ УСПЕШНО ЗАВЕРШЕНЫ ===");
            Console.ReadLine();

        }
    }
}