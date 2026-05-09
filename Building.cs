using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HW13_Inheritance
{
    class Building
    {
        public string Adress { get; set; }
        public double Lenght { get; set; }
        public double Widht { get; set; }
        public double Height { get; set; }

        public Building(string adress, double lenght, double widht, double height)
        {
            this.Adress = adress;
            this.Lenght = lenght;
            this.Widht = widht;
            this.Height = height;
        }
        public string Print()
        {
            return $"Адрес здания: {Adress};\nДлина здания: {Lenght};\nШирина здания: {Widht};\nВысота здания: {Height};";
        }
    }
}
