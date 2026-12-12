using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public abstract class User
    {
        private static int _userCount = 0;
        private string _phoneNumber;
        private string _email;
        private int _age;

        public Guid Id { get; }
        public DateTime RegistrationDate { get; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                {
                    throw new ArgumentException("Некорректный формат Email: поле пустое или отсутствует символ @");
                }
                _email = value;
            }
        }

        public int Age
        {
            get => _age;
            set
            {
                if (value < 0 || value > 120)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Возраст не может быть отрицательным или превышать 120 лет.");
                }
                _age = value;
            }
        }

        public bool IsAdult => Age >= 18;

        public UserStatus Status { get; private set; }

        public User(string firstName, string lastName, string email, int age, string phoneNumber)
        {
            Id = Guid.NewGuid();
            RegistrationDate = DateTime.UtcNow;

            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Age = age;
            _phoneNumber = phoneNumber;

            Status = UserStatus.Active;
            _userCount++;
        }

        public string GetPhoneNumber()
        {
            return _phoneNumber;
        }

        public void SetPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                throw new ArgumentException("Номер телефона не может быть пустым.");
            }
            _phoneNumber = phoneNumber;
        }

        public void Activate() => Status = UserStatus.Active;
        public void Deactivate() => Status = UserStatus.Inactive;
        public void Block() => Status = UserStatus.Blocked;

        public void UpdatePersonalInfo(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        public static int GetUserCount()
        {
            return _userCount;
        }

        public abstract string GetRole();

        public virtual string GetInfo()
        {
            return $"[{GetRole()}] {FirstName} {LastName} (ID: {Id}) | Возраст: {Age} | Email: {Email} | Статус: {Status}";
        }

    }
}