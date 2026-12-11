// See https://aka.ms/new-console-template for more information
using System;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тест");

           
            TestUser user1 = new TestUser("Иван", "Иванов", "ivan@mail.ru", 20, "+79991234567");

            Console.WriteLine($"Создан пользователь: {user1.FirstName} {user1.LastName}");
            Console.WriteLine($"Статус: {user1.Status}");

            try
            {
                user1.Email = "плохой_емейл";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка перехвачена: {ex.Message}");
            }

            Console.ReadLine();
        }
    }

    public class TestUser : User
    {
        public TestUser(string firstName, string lastName, string email, int age, string phoneNumber)
            : base(firstName, lastName, email, age, phoneNumber)
        {
        }
    }
}
