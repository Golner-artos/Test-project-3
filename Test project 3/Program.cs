using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Test_project_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Website website = new Website();
            website.GetName();

            Journal journal = new Journal();
            journal.Set_name();
            journal.Get_name();

            Shop shop = new Shop();
            shop.Set_name();
            shop.Get_name();

            Reservoir tank = new Reservoir(1000, "Steel", 500);

            tank.GetInfo();
            tank.Fill(200);
            tank.Empty(300);
            tank.Fill(700);
            tank.GetInfo();
        }
    }

}
