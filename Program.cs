using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana01_Dia02_Variables
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Datos de una habitación
            string nombreHabitacion = "Sala de reuniones";
            int planta = 3;
            double ancho = 6.5;
            double largo = 8.2;
            double alto = 2.8;
            bool tieneVentana = true;

            //Calcular área
            double area = ancho * largo;

            //Calcular volumen
            double volumen = ancho * largo * alto;

            //Mostrar información
            Console.WriteLine("=== FICHA DE HABITACIÓN ===");
            Console.WriteLine("Nombre: " + nombreHabitacion);
            Console.WriteLine("Planta: " + planta);
            Console.WriteLine("Ancho: " + ancho + "m");
            Console.WriteLine("Largo: " + largo + "m");
            Console.WriteLine("Área: " + area + "m²");
            Console.WriteLine("Volumen: " + volumen + "m3");
            Console.WriteLine("¿Tiene ventana? " + tieneVentana);

            Console.ReadLine();

        }
    }
}
