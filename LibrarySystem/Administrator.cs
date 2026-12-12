using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem
{
    public class Administrator : User
    {
        public int AccessLevel { get; set; }
        public int BlockedUsersCount { get; private set; }

        public Administrator(string firstName, string lastName, string email, int age, string phoneNumber, int accessLevel = 1)
        : base(firstName, lastName, email, age, phoneNumber)
        {
            AccessLevel = accessLevel;
            BlockedUsersCount = 0;
        }

        public void BlockUser(User targetUser)
        {
            if (targetUser == this)
            {
                throw new InvalidOperationException("Администратор безопасности не имеет права заблокировать сам себя!");
            }

            targetUser.Block();
            BlockedUsersCount++;
            Console.WriteLine($"[БЕЗОПАСНОСТЬ]: Пользователь {targetUser.FirstName} {targetUser.LastName} был заблокирован");
        }

        public void UnblockUser(User targetUser)
        {
            targetUser.Activate();
            Console.WriteLine($"[БЕЗОПАСНОСТЬ]: Пользователь {targetUser.FirstName} {targetUser.LastName} разблокирован");
        }

        public override string GetRole() => "Administrator";

        public override string GetInfo()
        {
            return $"{base.GetInfo()} | Уровень доступа: {AccessLevel} | Заблокировано пользователей: {BlockedUsersCount}";
        }



    }
}
