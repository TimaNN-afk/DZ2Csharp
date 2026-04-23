using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2Csharp
{
    internal static class Task3
    {

        private static uint _size;
        private static int[] _arr;
        private static int num;

        private static void RandArr()
        {
            var rand = new Random();
            for (int i = 0; i < _size; i++)
            {
                _arr[i] = rand.Next(25);
            }
        }
        private static void InputArr()
        {
            var input = "";
            for (int i = 0; i < _size; i++)
            {
                while (true)
                {

                    Console.Write($"Введите число № {i + 1}: ");
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out _arr[i]))
                    {
                        Console.WriteLine("Неверный ввод, введите еще раз");
                    }
                }
            }
        }
        private static uint Search()
        {
            uint count = 0;
            for (int i = 0; i < _size; i++)
            {
                if (num == _arr[i])
                {
                    count++;
                }
            }
            return count;
        }
        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 3. Программа считающая сколько число встречается в массив");
            while (true)
            {
                Console.Write("Введите длину массива: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _size))
                {
                    if (_size <= 0)
                    {
                        Console.WriteLine("Введенное число не может быть длинной массива, введите еще раз");
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                Console.WriteLine("Неверный ввод, введите еще раз");
            }
            _arr = new int[_size];
            while (true)
            {
                Console.Write("Введите 1 если хотите ввести числа самому, 2 если рандом: ");
                input = Console.ReadLine();
                if (input.Equals("1"))
                {
                    InputArr();
                    break;
                }
                else if (input.Equals("2"))
                {
                    RandArr();
                    break;
                }
                else
                {
                    Console.WriteLine("Неверный ввод, введите еще раз");
                }
            }
            for (int i = 0; i < _size; i++)
            {
                Console.Write(_arr[i] + " ");
            }
            Console.WriteLine();
            while (true)
            {
                Console.Write("Введите число для поиска: ");
                input = Console.ReadLine();
                if (!int.TryParse(input, out num))
                {
                    Console.WriteLine("Неверный ввод, введите еще раз");
                }
                else
                {
                    break;
                }
            }
            Console.WriteLine($"Кол-во: {Search()}");
        }
    }
}
