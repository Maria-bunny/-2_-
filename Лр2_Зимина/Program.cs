using System;
using System.Numerics;

namespace ConsoleApp2
{
    class ProgramMariaBigInteger
    {

        static int get_value(string message)
        {
            // Обработка ввода чисел
            int number = -1;
            bool flag = false;
            while (!flag)
            {
                Console.Write(message);
                string data = Console.ReadLine();
                try
                {
                    number = int.Parse(data);
                    if (number > 0)
                        flag = true;
                    else
                        Console.WriteLine("Число должно быть больше нуля!");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

            }
            return number;
        }

        static BigInteger sqare_sum_project(int N)
        {
            if (N == 1) return 1;

            else
            {
                return summ_of_sqares_calculate(N);
            }
        }

        static BigInteger summ_of_sqares_calculate(int N)
        {
            if (N == 1) return 0;

            BigInteger current_number = sqare_sum_project(N - 1);
            BigInteger new_number = summ_of_sqares_calculate(N - 1) + current_number * current_number;
            return new_number;
        }


        static void Main(string[] args)
        {
            int n = get_value("Введите число N (N - кол-во выводимых чисел последовательности, начинающейся с единицы в которой каждый следующий член равен сумме квадратов всех предыдущих.)\n");
            BigInteger summ = sqare_sum_project(n);
            Console.WriteLine("Конечное число: " + summ);
            // 10 число - 12 864 938 683 278 671 740 537 145 998 360 961 546 653 259 485 195 806
            // Можно использовать BigInteger
        }
    }
}