using Task3;

namespace Task3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Патерну 'Одинак'\n");

            Parallel.Invoke(
                () => AuthenticateInThread("Олег"),
                () => AuthenticateInThread("Марія"),
                () => AuthenticateInThread("Іван"),
                () => AuthenticateInThread("Анна"),
                () => AuthenticateInThread("Софія")
            );

            Console.ReadLine();
        }

        static void AuthenticateInThread(string userName)
        {
            Authenticator auth = Authenticator.Instance;
            auth.Login(userName);
        }
    }
}