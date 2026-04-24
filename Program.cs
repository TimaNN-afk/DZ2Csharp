namespace DZ2Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var input = "";
            Console.WriteLine("ДЗ номер 2");
            while (true)
            {
                Console.Write("\n\nВведите число от 1 до 4 для выбора задачи ( exit - закончить процесс) : ");
                input = Console.ReadLine();
                if (input.Equals("exit"))
                {
                    Console.WriteLine("Завершения процесса");
                    break;
                }
                else if (uint.TryParse(input, out uint result))
                {
                    switch (result)
                    {
                        case 1: Task1.WorkingUser(); break;
                        case 2: Task2.WorkingUser(); break;
                        case 3: Task3.WorkingUser(); break;
                        case 4: Task4.WorkingUser(); break;
                        default:
                            Console.WriteLine("Неверный ввод, введите еще раз");
                            break;
                    }
                    continue;
                }
                Console.WriteLine("Неверный ввод, введите еще раз");
            }
        }
    }
}
