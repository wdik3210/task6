using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _34254
{
    class Vector
    {

        public double[] coordinates {  get; set; } //получать,изменять 
        public Vector(double x, double y, double z)
        {
            coordinates = new double[] { x, y, z };
        }
        
        public static Vector Sum(Vector v1, Vector v2)
        {
            return new Vector(v1.coordinates[0] + v2.coordinates[0],
            v1.coordinates[1] + v2.coordinates[1],
            v1.coordinates[2] + v2.coordinates[2]);
        }
        public static Vector Subtract(Vector v1, Vector v2)
        {
            return new Vector(v1.coordinates[0] - v2.coordinates[0],
            v1.coordinates[1] - v2.coordinates[1],
            v1.coordinates[2] - v2.coordinates[2]);
        }
        public void Display()
        {
            Console.WriteLine($"({coordinates[0]}, {coordinates[1]}, {coordinates[2]} )");
        }
        ~Vector()
        {
            Console.WriteLine("Объект удалён");
        }
    }
    class Program
    {
        static void Main()
        {
            Vector vector1 = new Vector(1, 2, 3);
            Vector vector2 = new Vector(4, 5, 6);
            Console.WriteLine("Вектор 1:");
            vector1.Display();
            Console.WriteLine("Вектор 2:");
            vector2.Display();
            Console.WriteLine("Сумма векторов:");
            Vector sum = Vector.Sum(vector1, vector2);
            sum.Display();
            Console.WriteLine("Разность векторов:");
            Vector difference = Vector.Subtract(vector1, vector2);
            difference.Display();
            Console.WriteLine();
            Console.ReadKey();   
        }

    }


}
