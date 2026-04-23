using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2Csharp
{
    internal static class Task1
    {
        private static uint _size;
        private static int[] _arr;

        private static void RandArr()
        {
            var rand = new Random();
            for (int i = 0; i < _size; i++)
            {
                _arr[i] = rand.Next(0, 15);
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
                    if (int.TryParse(input, out _arr[i]))
                    {
                        if (_arr[i] < 0)
                        {
                            Console.WriteLine("Неверный ввод, введите еще раз");
                            continue;
                        }
                        else
                        {
                            break;
                        }
                    }
                    Console.WriteLine("Неверный ввод, введите еще раз");
                }
            }
        }
        private static void RemovingZeros()
        {
            var tempArr = new int[_size];
            for (int i = 0, j = 0; i < _size; i++)
            {
                if (_arr[i] != 0)
                {
                    tempArr[j] = _arr[i];
                    j++;
                }

            }
            for (int i = 0; i < _size; i++)
            {
                if (tempArr[i] != 0)
                {
                    _arr[i] = tempArr[i];
                }
                else
                {
                    _arr[i] = -1;
                }
            }
        }
        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 1. Программа удаляющая и сдвигающая массив");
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
            RemovingZeros();
            for (int i = 0; i < _size; i++)
            {
                Console.Write(_arr[i] + " ");
            }
        }
    }
}
