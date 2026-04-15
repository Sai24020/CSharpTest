using System;

class Program
{
    static void Main()
    {
        bool fortsatt = true;

        while (fortsatt)
        {
            Console.WriteLine("\n -------------------------------");
            Console.WriteLine("||    " + "Välj en övning (1-14)" + "    ||");
            Console.WriteLine(" -------------------------------\n");
            for (int i = 1; i <= 14; i++)
                Console.WriteLine($"Övning {i}");

            Console.Write("Ditt val: ");
            int val = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (val)
            {
                case 1: Ovning1(); break;
                case 2: Ovning2(); break;
                case 3: Ovning3(); break;
                case 4: Ovning4(); break;
                case 5: Ovning5(); break;
                case 6: Ovning6(); break;
                case 7: Ovning7(); break;
                case 8: Ovning8(); break;
                case 9: Ovning9(); break;
                case 10: Ovning10(); break;
                case 11: Ovning11(); break;
                case 12: Ovning12(); break;
                case 13: Ovning13(); break;
                case 14: Ovning14(); break;
                default: Console.WriteLine("Fel val."); break;
            }

            Console.WriteLine();
            Console.Write("Vill du köra en till? (y/n): ");
            string svar = Console.ReadLine().Trim().ToLower();

            if (svar != "y")
                fortsatt = false;

            Console.Clear();
        }
    }
    
// Övning 1
    static void Ovning1()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (1)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Resultat: " + (a + b));
    }

// Övning 2
    static void Ovning2()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (2)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Tal 3: ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine("Resultat: " + ((a + b + c) * 2));
    }

// Övning 3
    static void Ovning3()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (3)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Vad heter du? ");
        string namn = Console.ReadLine();

        Console.WriteLine("Hej " + namn);
    }

// Övning 4
    static void Ovning4()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (4)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Bas: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Höjd: ");
        double h = double.Parse(Console.ReadLine());

        double area = 0.5 * b * h;

        Console.WriteLine("Triangelns area: " + area);
    }

// Övning 5
    static void Ovning5()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (5)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Tal 3: ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine($"{a} x {b} x {c} = {a * b * c}");
    }
    
// Övning 6
    static void Ovning6()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (6)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Tal 3: ");
        double c = double.Parse(Console.ReadLine());

        Console.Write("Tal 4: ");
        double d = double.Parse(Console.ReadLine());

        Console.WriteLine("Medelvärde: " + (a + b + c + d) / 4);
    }

// Övning 7
    static void Ovning7()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (7)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Tal 3: ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine("(tal1 + tal2) * tal3 = " + (a + b) * c);
        Console.WriteLine("tal1*tal3 + tal2*tal3 = " + (a * c + b * c));
    }

// Övning 8
    static void Ovning8()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (8)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Bokstav 1: ");
        char a = char.Parse(Console.ReadLine());

        Console.Write("Bokstav 2: ");
        char b = char.Parse(Console.ReadLine());

        Console.Write("Bokstav 3: ");
        char c = char.Parse(Console.ReadLine());

        Console.WriteLine($"{c} {b} {a}");
    }

// Övning 9                           
    static void Ovning9()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (9)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine($"Före byte: a={a}, b={b}");

        int temp = a;
        a = b;
        b = temp;

        Console.WriteLine($"Efter byte: a={a}, b={b}");
    }

// Övning 10
    static void Ovning10()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (10)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Skriv ett tal: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"{n} x {i} = {n * i}");
        }
    }

// Övning 11
    static void Ovning11()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (11)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Tal 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Tal 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("Addition: " + (a + b));
        Console.WriteLine("Subtraktion: " + (a - b));
        Console.WriteLine("Multiplikation: " + (a * b));
        Console.WriteLine("Division: " + (a / b));
        Console.WriteLine("Restprodukt: " + (a % b));
    }

// Övning 12
    static void Ovning12()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (12)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("Skriv en sträng: ");
        string text = Console.ReadLine();

        Console.WriteLine(text + text + text);
        Console.WriteLine(text + " " + text + " " + text);

        Console.WriteLine($"{text}{text}{text}");
        Console.WriteLine($"{text} {text} {text}");
    }

// Övning 13
    static void Ovning13()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (13)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.Write("\nCelsius: ");
        double c = double.Parse(Console.ReadLine());

        double f = (c * 9 / 5) + 32;
        double k = c + 273.15;

        Console.WriteLine("\nCelsius: " + c + "\nFahrenheit: " + f + "\n*******************************************");
        Console.WriteLine("Celsius: " + c + "\nKelvin: " + k);
    }

// Övning 14
    static void Ovning14()
    {
        Console.WriteLine("\n ---------------------------------");
        Console.WriteLine("||   " + "Vällkomna till övning (14)" + "   ||");
        Console.WriteLine(" ---------------------------------\n");

        Console.WriteLine("Pi med 4 decimaler: " + Math.PI.ToString("F4"));
        Console.WriteLine("Pi med 2 decimaler: " + Math.PI.ToString("F2"));
        Console.WriteLine("Pi i exponentiell form: " + Math.PI.ToString("E"));    
    }
}