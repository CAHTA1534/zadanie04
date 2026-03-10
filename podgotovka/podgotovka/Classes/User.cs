using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace podgotovka.Classes
{
    internal class User
    {
        public static user lastUser;
        public static user getUser(string login , string password) {
            lastUser = DataBase.Context.user.Where(u => u.login == login && u.password == password).FirstOrDefault();
            return lastUser;
        }
    }
}
