using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_project_3
{
    internal class Website
    {
        private string name;
        private string path;
        private string ip;
        private string description;

        public void Set_name()
        {
            Console.WriteLine("Set name: ");
            name = Console.ReadLine();

            Console.WriteLine("Set path: ");
            path = Console.ReadLine();

            Console.WriteLine("Set title: ");
            ip = Console.ReadLine();

            Console.WriteLine("Set description: ");
            description = Console.ReadLine();
        }
        public void Get_name()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Path: " + path);
            Console.WriteLine("Ip: " + ip);
            Console.WriteLine("Description: " + description);
        }
        public string GetName() => name;
        public string GetIP() => ip;
    }
}
