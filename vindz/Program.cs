
using System;

class Program
{
    static void Main()
    {
        // Task1

//        Money money1 = new Money(100, 50);
//        Money money2 = new Money(50, 25);

//        while (true)
//        {
//            Console.WriteLine("\n===== МЕНЮ MONEY =====");
//            Console.WriteLine("1. Додавання (+)");
//            Console.WriteLine("2. Віднімання (-)");
//            Console.WriteLine("3. Ділення (/)");
//            Console.WriteLine("4. Множення (*)");
//            Console.WriteLine("5. Збільшення на 1 копійку (++)");
//            Console.WriteLine("6. Зменшення на 1 копійку (--)");
//            Console.WriteLine("7. Порівняння (<)");
//            Console.WriteLine("8. Порівняння (>)");
//            Console.WriteLine("9. Перевірка рівності (==)");
//            Console.WriteLine("10. Перевірка нерівності (!=)");
//            Console.WriteLine("11. Змінити грошові суми");
//            Console.WriteLine("0. Вихід");
//            Console.Write("Ваш вибір: ");

//            int choice = Convert.ToInt32(Console.ReadLine());

//            try
//            {
//                switch (choice)
//                {
//                    case 1:
//                        Console.WriteLine(money1 + money2);
//                        break;

//                    case 2:
//                        Console.WriteLine(money1 - money2);
//                        break;

//                    case 3:
//                        Console.Write("Введіть число: ");
//                        int div = Convert.ToInt32(Console.ReadLine());
//                        Console.WriteLine(money1 / div);
//                        break;

//                    case 4:
//                        Console.Write("Введіть число: ");
//                        int mul = Convert.ToInt32(Console.ReadLine());
//                        Console.WriteLine(money1 * mul);
//                        break;

//                    case 5:
//                        money1++;
//                        Console.WriteLine("Результат: " + money1);
//                        break;

//                    case 6:
//                        money1--;
//                        Console.WriteLine("Результат: " + money1);
//                        break;

//                    case 7:
//                        Console.WriteLine(money1 < money2);
//                        break;

//                    case 8:
//                        Console.WriteLine(money1 > money2);
//                        break;

//                    case 9:
//                        Console.WriteLine(money1 == money2);
//                        break;

//                    case 10:
//                        Console.WriteLine(money1 != money2);
//                        break;

//                    case 11:
//                        Console.Write("Гривні першої суми: ");
//                        int g1 = Convert.ToInt32(Console.ReadLine());

//                        Console.Write("Копійки першої суми: ");
//                        int k1 = Convert.ToInt32(Console.ReadLine());

//                        Console.Write("Гривні другої суми: ");
//                        int g2 = Convert.ToInt32(Console.ReadLine());

//                        Console.Write("Копійки другої суми: ");
//                        int k2 = Convert.ToInt32(Console.ReadLine());

//                        money1 = new Money(g1, k1);
//                        money2 = new Money(g2, k2);

//                        Console.WriteLine("Перша сума: " + money1);
//                        Console.WriteLine("Друга сума: " + money2);
//                        break;

//                    case 0:
//                        return;

//                    default:
//                        Console.WriteLine("Невірний вибір!");
//                        break;
//                }
//            }
//            catch (BankruptException ex)
//            {
//                Console.WriteLine("Помилка: " + ex.Message);
//            }
//            catch (DivideByZeroException ex)
//            {
//                Console.WriteLine("Помилка: " + ex.Message);
//            }
//            catch (OverflowException)
//            {
//                Console.WriteLine("Занадто велике значення!");
//            }
//            catch (Exception)
//            {
//                Console.WriteLine("Помилка введення даних!");
//            }
//        }
//    }
//}
//class BankruptException : ApplicationException
//{
//    public BankruptException(string message) : base(message)
//    {
//    }
//}
//class Money
//{
//    private long kopecks;
//    public Money(int hryvnias, int kop)
//    {
//        long total = (long)hryvnias * 100 + kop;

//        if (total < 0)
//            throw new BankruptException("Банкрут! Сума не може бути від'ємною.");

//        kopecks = total;
//    }
//    private Money(long total)
//    {
//        if (total < 0)
//            throw new BankruptException("Банкрут! Сума не може бути від'ємною.");

//        kopecks = total;
//    }
//    public override string ToString()
//    {
//        return (kopecks / 100) + " грн " +
//               (kopecks % 100).ToString("D2") + " коп.";
//    }

//    public static Money operator +(Money a, Money b)
//    {
//        return new Money(checked(a.kopecks + b.kopecks));
//    }

//    public static Money operator -(Money a, Money b)
//    {
//        return new Money(checked(a.kopecks - b.kopecks));
//    }

//    public static Money operator /(Money a, int number)
//    {
//        if (number == 0)
//            throw new DivideByZeroException("На нуль ділити не можна!");

//        if (number < 0)
//            throw new BankruptException("Банкрут! Результат від'ємний.");

//        return new Money(a.kopecks / number);
//    }

//    public static Money operator *(Money a, int number)
//    {
//        if (number < 0)
//            throw new BankruptException("Банкрут! Результат від'ємний.");

//        return new Money(checked(a.kopecks * number));
//    }

//    public static Money operator ++(Money a)
//    {
//        return new Money(checked(a.kopecks + 1));
//    }

//    public static Money operator --(Money a)
//    {
//        return new Money(checked(a.kopecks - 1));
//    }

//    public static bool operator <(Money a, Money b)
//    {
//        return a.kopecks < b.kopecks;
//    }

//    public static bool operator >(Money a, Money b)
//    {
//        return a.kopecks > b.kopecks;
//    }

//    public static bool operator ==(Money a, Money b)
//    {
//        return a.kopecks == b.kopecks;
//    }
//    public static bool operator !=(Money a, Money b)
//    {
//        return a.kopecks != b.kopecks;
//    }
//    public override bool Equals(object obj)
//    {
//        if (obj is Money)
//            return kopecks == ((Money)obj).kopecks;

//        return false;
//    }
//    public override int GetHashCode()
//    {
//        return kopecks.GetHashCode();
//    }
//}
