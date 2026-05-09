using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW13_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ad = "СПб, улица Парашютная, дом 6";
            Building cottage = new Building(ad, 20.4, 15.3, 6);

            string ad2 = "СПб, улица Ленина, дом 23";
            MultiBuilding house = new MultiBuilding(ad2, 30.4, 50.1, 23, 5);

            Console.WriteLine("Из класса Building");
            Console.WriteLine(cottage.Print());

            Console.WriteLine("Из класса MultiBuilding");
            Console.WriteLine(house.Print());
        }
    }
}
