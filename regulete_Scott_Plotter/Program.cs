using ScottPlot;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RotacionTriangulo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Programa regilete");

            // Puntos del triángulo 1 
            double[,] puntos = new double[3, 2];

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nPunto {(char)('A' + i)}:");

                Console.Write("X: ");
                puntos[i, 0] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Y: ");
                puntos[i, 1] = Convert.ToDouble(Console.ReadLine());
            }
           
            Console.WriteLine("\nIngresa el ángulo de rotación en grados:");
            double angulo = Convert.ToDouble(Console.ReadLine());

            // Convertir a radianes
            double rad = angulo * Math.PI / 180;

            double[,] rotados = new double[3, 2];

            // Rotación
            for (int i = 0; i < 3; i++)
            {
                double x = puntos[i, 0];
                double y = puntos[i, 1];

                rotados[i, 0] = x * Math.Cos(rad) - y * Math.Sin(rad);
                rotados[i, 1] = x * Math.Sin(rad) + y * Math.Cos(rad);
            }

            Console.WriteLine("\nPuntos rotados:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"({rotados[i, 0]:F2}, {rotados[i, 1]:F2})");
            }

            //Segundo triangulo 
            double[,] Dpuntos = new double[3, 2];
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\nPunto {(char)('D' + i)}:");

                Console.Write("X: ");
                Dpuntos[i, 0] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Y: ");
                Dpuntos[i, 1] = Convert.ToDouble(Console.ReadLine());

            }
            Console.WriteLine("\nIngresa el ángulo de rotación en grados:");
            double angulo2 = Convert.ToDouble(Console.ReadLine());

           //Convertir a radianes
           double rad1 = angulo2 * Math.PI / 180;

            double[,] rotados2 = new double[3, 2];

            // Rotación
            for (int i = 0; i < 3; i++)
            {
                double x1 = Dpuntos[i, 0];
                double y1 = Dpuntos[i, 1];

                rotados2[i, 0] = x1 * Math.Cos(rad1) - y1 * Math.Sin(rad1);
                rotados2[i, 1] = x1 * Math.Sin(rad1) + y1 * Math.Cos(rad1);
            }

            Console.WriteLine("\nPuntos rotados:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"({rotados2[i, 0]:F2}, {rotados2[i, 1]:F2})");
            }
           
            // GRAFICAR
            var plot = new Plot();


            // Triángulo original
            double[] xO = { puntos[0, 0], puntos[1, 0], puntos[2, 0], puntos[0, 0] };
            double[] yO = { puntos[0, 1], puntos[1, 1], puntos[2, 1], puntos[0, 1] };

            plot.Add.Scatter(xO, yO);
            plot.Add.Marker(puntos[0, 0], puntos[0, 1]).Color = Colors.Red;
            plot.Add.Marker(puntos[1, 0], puntos[1, 1]).Color = Colors.Red;
            plot.Add.Marker(puntos[2, 0], puntos[2, 1]).Color = Colors.Red;

            // Triángulo rotado
            double[] xR = { rotados[0, 0], rotados[1, 0], rotados[2, 0], rotados[0, 0] };
            double[] yR = { rotados[0, 1], rotados[1, 1], rotados[2, 1], rotados[0, 1] };

            plot.Add.Scatter(xR, yR);
            plot.Add.Marker(rotados[0, 0], rotados[0, 1]).Color = Colors.Blue;
            plot.Add.Marker(rotados[1, 0], rotados[1, 1]).Color = Colors.Blue;
            plot.Add.Marker(rotados[2, 0], rotados[2, 1]).Color = Colors.Blue;
            
            // GRAFICAR SEGUNDO TRIANGULO 
            

            // Triángulo original
            double[] xo = { Dpuntos[0, 0], Dpuntos[1, 0], Dpuntos[2, 0], Dpuntos[0, 0] };
            double[] yo = { Dpuntos[0, 1], Dpuntos[1, 1], Dpuntos[2, 1], Dpuntos[0, 1] };

            plot.Add.Scatter(xo, yo);
            plot.Add.Marker(Dpuntos[0, 0], Dpuntos[0, 1]).Color = Colors.Black;
            plot.Add.Marker(Dpuntos[1, 0], Dpuntos[1, 1]).Color = Colors.Black;
            plot.Add.Marker(Dpuntos[2, 0], Dpuntos[2, 1]).Color = Colors.Black;

            // Triángulo rotado
            double[] xr = { rotados2[0, 0], rotados2[1, 0], rotados2[2, 0], rotados2[0, 0] };
            double[] yr = { rotados2[0, 1], rotados2[1, 1], rotados2[2, 1], rotados2[0, 1] };

            plot.Add.Scatter(xr, yr);
            plot.Add.Marker(rotados2[0, 0], rotados2[0, 1]).Color = Colors.Purple;
            plot.Add.Marker(rotados2[1, 0], rotados2[1, 1]).Color = Colors.Purple;
            plot.Add.Marker(rotados2[2, 0], rotados2[2, 1]).Color = Colors.Purple;


            string file = "rotacion1.png";
            plot.SavePng(file, 900, 600);
            Console.WriteLine($"\nGráfica guardada como: {file}");

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = file,
                UseShellExecute = true
            });
        
        }
    }
}

