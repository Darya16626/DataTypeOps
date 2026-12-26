using System;
using System.Globalization;

namespace Praktos2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Комплексное консольное приложение.\n");

            Task1_CountOff();
            Console.WriteLine(new string('-', 50));

            Task2_RightTriangle();
            Console.WriteLine(new string('-', 50));

            Task3_HospitalQueue();
            Console.WriteLine(new string('-', 50));

            Task4_BankDeposit();
            Console.WriteLine(new string('-', 50));

            Task5_SpeedFine();

            Console.WriteLine("\nРабота программы завершена. Нажмите любую клавишу для выхода.");
            Console.ReadKey();
        }

        static void Task1_CountOff()
        {
            Console.WriteLine("1. Расчёт на первый-второй");
            int n = ReadInt("Введите номер Сережи в шеренге (N): ");

            if (n <= 0)
            {
                Console.WriteLine("Ошибка: номер должен быть натуральным числом.");
                return;
            }

            if (n % 2 == 1)
                Console.WriteLine($"Сережа (N = {n}) скажет: «Первый».");
            else
                Console.WriteLine($"Сережа (N = {n}) скажет: «Второй».");
        }

        static void Task2_RightTriangle()
        {
            Console.WriteLine("2. Прямоугольный треугольник");
            double a = ReadDouble("Введите сторону a: ");
            double b = ReadDouble("Введите сторону b: ");
            double c = ReadDouble("Введите сторону c: ");

            if (a <= 0 || b <= 0 || c <= 0 ||
                a + b <= c || a + c <= b || b + c <= a)
            {
                Console.WriteLine("Ошибка: треугольник с такими сторонами не существует.");
                return;
            }

            const double eps = 0.000001;

            bool rightA = Math.Abs(a * a - (b * b + c * c)) < eps;
            bool rightB = Math.Abs(b * b - (a * a + c * c)) < eps;
            bool rightC = Math.Abs(c * c - (a * a + b * b)) < eps;

            if (rightA || rightB || rightC)
            {
                Console.WriteLine("Треугольник является прямоугольным.");
            }
            else
            {
                double cosC = (a * a + b * b - c * c) / (2.0 * a * b);
                double angleC = Math.Acos(cosC) * 180.0 / Math.PI;
                Console.WriteLine($"Треугольник не прямоугольный. Угол C = {angleC:F2} градусов.");
            }
        }

        static void Task3_HospitalQueue()
        {
            Console.WriteLine("3. Очередь в больнице");
            int k = ReadInt("Введите номер Сергея в очереди: ");

            if (k <= 0)
            {
                Console.WriteLine("Ошибка: номер в очереди должен быть натуральным числом.");
                return;
            }

            int peopleBefore = k - 1;
            int waitMinutes = peopleBefore * 20;

            const int LastAcceptMinutes = 8 * 60;

            if (waitMinutes <= LastAcceptMinutes)
            {
                int hours = waitMinutes / 60;
                int minutes = waitMinutes % 60;
                Console.WriteLine($"Перед Сергеем {peopleBefore} чел. Ему ждать {hours} ч {minutes} мин — стоять стоит.");
            }
            else
            {
                Console.WriteLine("Перед Сергеем слишком много людей: его не примут до закрытия (последний приём в 17:00). Стоять не стоит.");
            }
        }

        static void Task4_BankDeposit()
        {
            Console.WriteLine("4. Банковский вклад");
            Console.WriteLine("Виды вкладов: 1 — на 1 год под 7%, 2 — на 3 года под 8%, 3 — на 5 лет под 10%.");
            int type = ReadInt("Введите вид вклада (1, 2 или 3): ");

            if (type < 1 || type > 3)
            {
                Console.WriteLine("Ошибка: такого вида вклада нет.");
                return;
            }

            double amount = ReadDouble("Введите сумму вклада (руб.): ");
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: сумма должна быть положительной.");
                return;
            }

            int years;
            double rate;
            switch (type)
            {
                case 1: years = 1; rate = 7.0; break;
                case 2: years = 3; rate = 8.0; break;
                default: years = 5; rate = 10.0; break;
            }

            double profit = amount * rate / 100.0 * years;
            double total = amount + profit;

            Console.WriteLine($"Вклад: {years} г. под {rate:F0}% годовых.");
            Console.WriteLine($"Прибыль составит: {profit:F2} руб.");
            Console.WriteLine($"Сумма через {years} г.: {total:F2} руб.");
        }

        static void Task5_SpeedFine()
        {
            Console.WriteLine("5. Штраф за превышение скорости");
            double speed = ReadDouble("Введите скорость автомобиля (км/ч): ");

            if (speed < 0)
            {
                Console.WriteLine("Ошибка: скорость не может быть отрицательной.");
                return;
            }

            double excess = speed - 90.0;

            if (excess < 20)
            {
                Console.WriteLine("Скорость автомобиля допустима на данном участке");
            }
            else if (excess < 40)
            {
                Console.WriteLine("Превышение от 20 до 40 км/ч. Штраф: 500 рублей.");
            }
            else if (excess < 60)
            {
                Console.WriteLine("Превышение от 40 до 60 км/ч. Штраф: 1500 рублей.");
            }
            else if (excess < 80)
            {
                Console.WriteLine("Превышение от 60 до 80 км/ч. Штраф: 2500 рублей или лишение прав на 4 месяца.");
            }
            else
            {
                Console.WriteLine("Превышение от 80 км/ч. Штраф: 5000 рублей или лишение прав на полгода.");
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите число (разделитель - точка).");
            }
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                    return result;

                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число.");
            }
        }
    }
}