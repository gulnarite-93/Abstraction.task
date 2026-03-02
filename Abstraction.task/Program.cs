namespace Abstraction.task
{
    internal class Program
    {
        static void Main(string[] args)
        {




        }



    }



    public interface IAccount
    {
        bool PasswordChecker(string password);
        void ShowInfo();
    }

    public class User : IAccount
    {
        private static int _id;
        public int Id { get; }

        public string Fullname { get; set; }
        public string Email { get; set; }

        private string _password;

        public User(string fullname, string email, string password)
        {
            _id++;
            Id = _id;

            Fullname = fullname;
            Email = email;

            if (PasswordChecker(password))
            {
                _password = password;
            }
            else
            {
                Console.WriteLine("Password şərtləri ödəmir");

            }
        }

        public bool PasswordChecker(string password)
        {
            if (password.Length < 8)
                return false;
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                    hasUpper = true;
                if (char.IsLower(c))
                    hasLower = true;
                if (char.IsDigit(c))
                    hasDigit = true;

            }
            return hasUpper && hasLower && hasDigit;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Fullname: {Fullname}");
            Console.WriteLine($"Email: {Email}");
        }
    }

    public class Student
    {
        private static int _id;
        public int Id { get; }

        public string Fullname { get; set; }
        public int Point { get; set; }

        public Student(string fullname, int point)
        {
            _id++;
            Id = _id;

            Fullname = fullname;
            Point = point;

        }

        public void StudentInfo()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Fullname: {Fullname}");
            Console.WriteLine($"Point: {Point}");
        }



    }
}

