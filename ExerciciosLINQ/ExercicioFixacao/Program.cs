using System;
using System.Globalization;
using Course2.Entities2;

namespace Course2
{
    class Program2
    {
        static void Main(string[] args)
        {
            System.Console.Write("Enter full file path: ");
            string path = Console.ReadLine();
            System.Console.Write("Enter salary: ");
            double valor = double.Parse(Console.ReadLine());

            List<Employee> list = new List<Employee>();

            try{
                using (StreamReader sr = File.OpenText(path))
                {
                    while (!sr.EndOfStream)
                    {
                        string[] fields = sr.ReadLine().Split(',');
                        string name = fields[0];
                        string email = fields[1];
                        double salary = double.Parse(fields[2], CultureInfo.InvariantCulture);
                        list.Add(new Employee(name, email, salary));
                    }
                }

                var alf = list.Where(s => s.Salary > valor).OrderBy(e => e.Email).Select(e => e.Email);
                System.Console.WriteLine("Email of people whose salary is more than " + valor.ToString("F2", CultureInfo.InvariantCulture));
                foreach (string email in alf)
                {
                    System.Console.WriteLine(email);
                }

                var sum = list.Where(n => n.Name[0] == 'M').Select(s => s.Salary).Sum();
                System.Console.WriteLine("Sum of salary of people whose name starts with 'M': " + sum.ToString("F2", CultureInfo.InvariantCulture));
            }
            catch (IOException e)
            {
                System.Console.WriteLine("An error ocurred");
                System.Console.WriteLine(e.Message);
            }
        }
    }
}