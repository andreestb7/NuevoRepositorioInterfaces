using System;

class Program
{
    static void Main()
    {
        string[] dias = { "MARTES", "MIERCOLES", "JUEVES", "VIERNES", "SABADO", "DOMINGO" };

        while (true)
        {
            double[] ventas = new double[6];
            bool terminar = false;

            for (int i = 0; i < 6; i++)
            {
                string input = Console.ReadLine();
                if (input == null) return;
                ventas[i] = double.Parse(input.Replace('.', ','));

                if (i == 0 && ventas[i] == -1)
                {
                    terminar = true;
                }
            }

            if (terminar) break;

            double maxVenta = ventas[0];
            double minVenta = ventas[0];
            int idxMax = 0;
            int idxMin = 0;
            bool empateMax = false;
            bool empateMin = false;

            for (int i = 0; i < 6; i++)
            {
                if (ventas[i] > maxVenta)
                {
                    maxVenta = ventas[i];
                    idxMax = i;
                    empateMax = false;
                }
                else if (ventas[i] == maxVenta && i != idxMax)
                {
                    empateMax = true;
                }

                if (ventas[i] < minVenta)
                {
                    minVenta = ventas[i];
                    idxMin = i;
                    empateMin = false;
                }
                else if (ventas[i] == minVenta && i != idxMin)
                {
                    empateMin = true;
                }
            }

            double suma = 0;
            foreach (double v in ventas) suma += v;
            double media = suma / 6.0;

            string domingoMayor = ventas[5] > media ? "SI" : "NO";

            string diaMax = empateMax ? "EMPATE" : dias[idxMax];
            string diaMin = empateMin ? "EMPATE" : dias[idxMin];

            Console.WriteLine($"{diaMax} {diaMin} {domingoMayor}");
        }
    }
}
