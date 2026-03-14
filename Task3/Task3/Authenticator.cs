using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public sealed class Authenticator
    {
        private static Authenticator _instance;

        private static readonly object _lock = new object();

        private Authenticator()
        {
            Console.WriteLine("=> [Система] Створено єдиний екземпляр Authenticator.\n");
        }

        public static Authenticator Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new Authenticator();
                        }
                    }
                }
                return _instance;
            }
        }

        public void Login(string username)
        {
            Console.WriteLine($"Користувач {username} успішно авторизований. (Хеш автентифікатора: {this.GetHashCode()})");
        }
    }
}
