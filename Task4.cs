using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ2Csharp
{
    internal static class Task4
    {
        private static uint _row;
        private static uint _col;
        private static int[,] _arr;
        private static uint _inputCol1;
        private static uint _inputCol2;

        private static void RandArr()
        {
            var rand = new Random();
            for (int i = 0; i < _row; i++)
            {
                for (int j = 0; j < _col; j++)
                {
                    _arr[i, j] = rand.Next(0, 9);
                }
            }
        }
        private static void InputArr()
        {
            var input = "";
            for (int i = 0; i < _row; i++)
            {
                for (int j = 0; j < _col; j++)
                while (true)
                {

                    Console.Write($"Введите число № {j + 1} в столбце {i + 1}: ");
                    input = Console.ReadLine();
                    if (!int.TryParse(input, out _arr[i, j]))
                    {
                        Console.WriteLine("Неверный ввод, введите еще раз");
                    }
                }
            }
        }
        private static void RemovingArr()
        {
            _inputCol1--;
            _inputCol2--;
           var tempArr = new int[_row];
            for(int i = 0; i < _row; i++)
            {
                tempArr[i] = _arr[i, _inputCol1];
            }
            for (int i = 0; i < _row; i++)
            {
                _arr[i, _inputCol1] = _arr[i, _inputCol2];
            }
            for (int i = 0; i < _row; i++)
            {
                _arr[i, _inputCol2] = tempArr[i];
            }
        }
        public static void WorkingUser()
        {
            var input = "";

            Console.WriteLine("\nЗадача 4. Програма меняющая столбцы местами");
            while (true)
            {
                Console.Write("Введите кол-во строк массива: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _row))
                {
                    if (_row <= 0)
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
            while (true)
            {
                Console.Write("Введите кол-во стобцов массива: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _col))
                {
                    if (_col <= 0)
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
            _arr = new int[_row, _col];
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
            for (int i = 0; i < _row; i++)
            {
                for (int j = 0; j < _col; j++)
                {
                    Console.Write(_arr[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
            while (true)
            {
                Console.Write("Введите первый столбец который хотите поменять местами: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _inputCol1))
                {
                    if (_inputCol1 <= 0 && _inputCol1 > _col)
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
            while (true)
            {
                Console.Write("Введите первый столбец который хотите поменять местами: ");
                input = Console.ReadLine();
                if (uint.TryParse(input, out _inputCol2))
                {
                    if (_inputCol2 <= 0 && _inputCol2 > _col && _inputCol1 != _inputCol2)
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
            RemovingArr();
            for (int i = 0; i < _row; i++)
            {
                for (int j = 0; j < _col; j++)
                {
                    Console.Write(_arr[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
