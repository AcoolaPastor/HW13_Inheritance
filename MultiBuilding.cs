using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
    * конструктор с 5 параметрами – реализует вызов конструктора базового класса;
    * свойство get/set доступа к внутреннему полю класса;
    * метод Print(), который обращается к методу Print() базового класса Building для вывода 
информации о всех полях класса.
    * Класс MultiBuilding сделать таким, что не может быть унаследован.
*/
namespace HW13_Inheritance
{
     sealed class MultiBuilding:Building
    {
        public int Floors { get; set; }

        public MultiBuilding(string adress, double lenght, double widht, double height, int floors)
            :base(adress, lenght, widht, height)
        {
            this.Floors = floors;
        }
        public string Print()
        {
            string result = base.Print();
            result += $"\nЭтажей: {Floors};";
            return result;
        }
    }
}
