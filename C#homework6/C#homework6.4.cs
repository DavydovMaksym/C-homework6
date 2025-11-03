using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_homework6_4
{
    public class TemperatureArray
    {
        public double[] Temperatures { get; private set; }

        public TemperatureArray()
        {
            Temperatures = new double[7];
        }

        public double this[int index]
        {
            get
            {
                if (index < 0 || index > 6)
                {
                    throw new IndexOutOfRangeException("Day index must be between 0 and 6.");
                }
                return Temperatures[index];
            }
            set
            {
                if (index < 0 || index > 6)
                {
                    throw new IndexOutOfRangeException("Day index must be between 0 and 6.");
                }
                Temperatures[index] = value;
            }
        }

        public double GetAverageTemperature()
        {
            double sum = 0;
            for (int i = 0; i < Temperatures.Length; i++)
            {
                sum += Temperatures[i];
            }
            return sum / Temperatures.Length;
        }

        public void ShowAll()
        {
            string[] days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

            Console.WriteLine("Weekly temperatures:");
            for (int i = 0; i < Temperatures.Length; i++)
            {
                Console.WriteLine($"{days[i]}: {Temperatures[i]}°C");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            TemperatureArray week = new TemperatureArray();

            week[0] = 12.5;
            week[1] = 13.0;
            week[2] = 15.4;
            week[3] = 14.8;
            week[4] = 16.2;
            week[5] = 17.1;
            week[6] = 15.9;

            week.ShowAll();

            Console.WriteLine($"\nAverage temperature for the week: {week.GetAverageTemperature():F1}°C");

            Console.ReadKey();
        }
    }
}
