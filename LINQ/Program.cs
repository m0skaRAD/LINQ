using System.Net;

namespace LINQ
{
    internal class Program
    {   
        static int GetSum(int num)
        {
            int sum = 0;
            while(num > 0)
            {
                sum += num % 10;
                num /= 10;
            }
            return sum;
        }
        static void Main(string[] args)
        {
          List<Firm> firms = new List<Firm>() 
          {
            new Firm ("FoodDel", new DateOnly(1500, 12, 24), "Food Delivery", new SNF("Chinese", "Max", "Werstapen"), 628, "China",
            new List<Employee>()
            {
                new Employee(new SNF("Mesy", "Lionel", "Footbaler"), "Runner", "12355234", "messyl@gmail.com", 12000),
                new Employee(new SNF("Camberbech", "Luis", "Jonson"), "Manager", "234666123", "camberb@gmail.com", 20000)
            }),
            new Firm ("ITland", new DateOnly(2020, 8, 12), "IT", new SNF("White", "Oleg", "Coder"), 111, "German",
                new List<Employee>()
                {
                    new Employee(new SNF("Hacker", "Robot", "Mr"), "Programmer", "123599234", "mrrobot@gmail.com", 1200000),
                    new Employee(new SNF("Not", "Hasker", "Maxov"), "Designer", "8345792831", "maxovh@gmail.com", 50000)
                }),
            new Firm ("White&Black co", new DateOnly(1990, 2, 12), "Wine", new SNF("Black", "Dude", "Great"), 99, "London",
                new List<Employee>()
                {
                    new Employee(new SNF("Bordo", "Alex", "Bottle"), "Sommelier", "23987654", "alexov.wine@gmail.com", 35000),
                    new Employee(new SNF("Gordon", "Ramsay", "Chef"), "Creator", "55512345", "gordon@gmail.com", 42000),
                    new Employee(new SNF("Stark", "Tony", "Iron"), "Manager", "23111222", "directoriron@gmail.com", 50000)
                }),
            new Firm ("MakeThat", new DateOnly(2005, 3, 19), "Furniture", new SNF("Chim", "Kang", "Los"), 255, "Vietnam",
                new List<Employee>()
                {
                    new Employee(new SNF("Wood", "Lionel", "Master"), "Table maker", "98765432", "woody@gmail.com", 18000),
                    new Employee(new SNF("Ikea", "John", "Doe"), "Designer", "23445566", "di.no.design@gmail.com", 27000)
                }),
            new Firm ("MakeYouPopular", new DateOnly(2026, 9, 9), "Marketing", new SNF("Kenye", "West", "Raper"), 999, "Amerika",
                new List<Employee>()
                {
                    new Employee(new SNF("Swift", "Taylor", "Singer"), "SMM", "77788899", "taylor@gmail.com", 31000),
                    new Employee(new SNF("Musk", "Elon", "Tesla"), "Manager", "23000111", "notelonmusk@gmail.com", 65000),
                    new Employee(new SNF("Durov", "Pavel", "Telegramec"), "Front man", "44433322", "pavel@gmail.com", 48000)
            })
          };

            //var all = from s in firms where s._name != string.Empty select s;
            //var foodIn = from s in firms where s._name.Contains("Food") select s;
            //var marketingIn = from s in firms where s._busArea == "Marketing" select s;
            //var marketingorit_In = from s in firms where s._busArea == "Marketing" || s._busArea == "IT" select s;
            //var larger100 = from s in firms where s._amountWorkers > 100 select s;
            //var larger100lower300 = from s in firms where s._amountWorkers > 100 && s._amountWorkers < 300 select s;
            //var placedLondon = from s in firms where s._adress == "London" select s;
            //var whiteSurname = from s in firms where s._ownerName._surname == "White" select s;

            //DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            //var olderthan2 = from s in firms where s._foundDate.AddYears(2) < today select s;
            //var olderthan123days = from s in firms where s._foundDate.AddDays(123) == today select s;
            //var surnameandname = from s in firms where s._ownerName._surname == "Black" && s._name.Contains("White") select s;

            var all = firms.Where(s => s._name != string.Empty);
            var foodIn = firms.Where(s => s._name.Contains("Food"));
            var marketingIn = firms.Where(s => s._busArea == "Marketing");
            var marketingorit_In = firms.Where(s => s._busArea == "Marketing" || s._busArea == "IT");
            var larger100 = firms.Where(s => s._amountWorkers > 100);
            var larger100lower300 = firms.Where(s => s._amountWorkers > 100 && s._amountWorkers < 300);
            var placedLondon = firms.Where(s => s._adress == "London");
            var whiteSurname = firms.Where(s => s._ownerName._surname == "White");

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);
            var olderthan2 = firms.Where(s => s._foundDate.AddYears(2) < today);
            var olderthan123days = firms.Where(s => s._foundDate.AddDays(123) == today);
            var surnameandname = firms.Where(s => s._ownerName._surname == "Black" && s._name.Contains("White"));

            //foreach (var firm in surnameandname)
            //{
            //    firm.Print();
            //}

            var allEmployees = firms.Where(s => s._name == "FoodDel").SelectMany(s =>s._employees);
            var higherthan = firms.Where(s => s._name == "FoodDel").SelectMany(s => s._employees).Where(e => e._salary > 13000);
            var allManagers = firms.SelectMany(s => s._employees).Where(e => e._post == "Manager");
            var phonestarts23 = firms.SelectMany(s => s._employees).Where(e => e._phone[0] == '2' && e._phone[1] == '3');
            var emailDI = firms.SelectMany(s => s._employees).Where(e => e._email[0] == 'd' && e._phone[1] == 'i');
            var LionelName = firms.SelectMany(s => s._employees).Where(e => e._name._name == "Lionel");
            //foreach (var employee in LionelName)
            //{
            //    employee.Print();
            //}

            int[] intarray = new int[3] {121, 75, 81 };
            var ascending = intarray.OrderBy(x => GetSum(x));
            var descending = intarray.OrderByDescending(x => GetSum(x));
            foreach (var num in descending)
            {
                Console.WriteLine(num);
            }

          
        }
    }
}
