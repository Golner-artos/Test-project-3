using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_project_3
{
    internal class Journal
    {
        private string name;
        private int year;
        private string description;
        private string phone;
        private string email;

        public void Set_name()
        {
            Console.WriteLine("Set name: ");
            name = Console.ReadLine();
            Console.WriteLine("Set year: ");
            year = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Set description: ");
            description = Console.ReadLine();
            Console.WriteLine("Set phone: ");
            phone = Console.ReadLine();
            Console.WriteLine("Set email: ");
            email = Console.ReadLine();
        }
        public void Get_name()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Year: " + year);
            Console.WriteLine("Description: " + description);
            Console.WriteLine("Phone: " + phone);
            Console.WriteLine("Email: " + email);
        }
    }
}
