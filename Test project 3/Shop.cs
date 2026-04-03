using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_project_3
{
    internal class Shop
    {
        private string name;
        private string adress;
        private string profile;
        public string phone;
        public string email;

        public void Set_name()
        {
            Console.WriteLine("Set name: ");
            name = Console.ReadLine();
            Console.WriteLine("Set adress: ");
            adress = Console.ReadLine();
            Console.WriteLine("Set profile: ");
            profile = Console.ReadLine();
            Console.WriteLine("Set phone: ");
            phone = Console.ReadLine();
            Console.WriteLine("Set email: ");
            email = Console.ReadLine();
        }
        public void Get_name()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Adress: " + adress);
            Console.WriteLine("Profile: " + profile);
            Console.WriteLine("Phone: " + phone);
            Console.WriteLine("Email: " + email);
        }

    }
}
