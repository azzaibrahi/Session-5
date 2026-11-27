using System.Globalization;

namespace Session_5;


/// Assignment 4: Functions, Enum and Struct. Every exercise is in this one program and runs from top to bottom.

internal static class Program
{
    // ---------- Types used by the enum and struct exercises ----------

    private enum WeekDays
    {
        Monday,
        Tuesday,
        Wednesday,
        Thursday,
        Friday,
        Saturday,
        Sunday
    }

    private enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }

    [Flags]
    private enum Permissions
    {
        None = 0,
        Read = 1,
        Write = 2,
        Delete = 4,
        Execute = 8
    }

    private enum Colors
    {
        Red,
        Green,
        Blue
    }

    private sealed class Sample
    {
        public int Value { get; set; }
    }

    private struct PersonForArray
    {
        public PersonForArray(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; set; }
        public int Age { get; set; }
    }

    private struct PersonForOldest
    {
        public PersonForOldest(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public string Name { get; set; }
        public int Age { get; set; }
    }

    private struct Point
    {
        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double X { get; set; }
        public double Y { get; set; }
    }

    private static void Main()
    {
        Console.WriteLine("===== Assignment 4: Functions, Enum and Struct =====");

        Task01ValueTypeByValueAndByReference();
        Console.WriteLine();
        Task02ReferenceTypeByValueAndByReference();
        Console.WriteLine();
        Task03FourParameters();
        Console.WriteLine();
        Task04DigitSum();
        Console.WriteLine();
        Task05IsPrime();
        Console.WriteLine();
        Task06MinMaxArray();
        Console.WriteLine();
        Task07IterativeFactorial();
        Console.WriteLine();
        Task08ChangeChar();
        Console.WriteLine();
        Task09WeekDays();
        Console.WriteLine();
        Task10PersonArray();
        Console.WriteLine();
        Task11Season();
        Console.WriteLine();
        Task12Permissions();
        Console.WriteLine();
        Task13Colors();
        Console.WriteLine();
        Task14PointDistance();
        Console.WriteLine();
        Task15OldestPerson();

        Console.WriteLine();
        Console.WriteLine("===== All tasks finished =====");
        Console.Write("Press Enter to close...");
        Console.ReadLine();
    }

    // ==================== Functions ====================

    /// <summary>
    /// Q1: A value type holds its data directly. Passing by value copies it, so the caller's variable is unchanged.
    /// Passing with ref passes the address (0x12abc in the diagram), so the method edits the caller's variable.
    /// </summary>
    private static void Task01ValueTypeByValueAndByReference()
    {
        Console.WriteLine("=== Q1: Value type parameters: by value vs by reference ===");
        Console.WriteLine("By value: the method receives a COPY of the value.");
        Console.WriteLine("By ref:   the method receives the ADDRESS of the variable.");
        Console.WriteLine();

        var first = 10;
        ChangeValueByValue(first);
        Console.WriteLine($"After ChangeValueByValue: first = {first}  (still 10)");

        var second = 10;
        ChangeValueByRef(ref second);
        Console.WriteLine($"After ChangeValueByRef:   second = {second} (now 100)");
    }

    private static void ChangeValueByValue(int number)
    {
        number = 100;
        Console.WriteLine($"Inside ChangeValueByValue: number = {number}");
    }

    private static void ChangeValueByRef(ref int number)
    {
        number = 100;
        Console.WriteLine($"Inside ChangeValueByRef: number = {number}");
    }

    /// <summary>
    /// Q2: A reference type variable holds an address. Passing it by value copies that address: both variables point
    /// to the same object, so changing a field is visible, but assigning a new object to the parameter is not.
    /// Passing it with ref passes the variable itself, so even reassignment is visible to the caller.
    /// </summary>
    private static void Task02ReferenceTypeByValueAndByReference()
    {
        Console.WriteLine("=== Q2: Reference type parameters: by value vs by reference ===");
        Console.WriteLine("By value: a copy of the ADDRESS -> fields change, reassignment is local.");
        Console.WriteLine("By ref:   the caller's VARIABLE -> reassignment is visible too.");
        Console.WriteLine();

        var first = new Sample { Value = 10 };
        ChangeObjectByValue(first);
        Console.WriteLine($"After ChangeObjectByValue: first.Value = {first.Value} (field changed to 100, new object ignored)");

        var second = new Sample { Value = 10 };
        ChangeObjectByRef(ref second);
        Console.WriteLine($"After ChangeObjectByRef:   second.Value = {second.Value} (now points to the new object)");
    }

    private static void ChangeObjectByValue(Sample sample)
    {
        sample.Value = 100;                  // same object, so the caller sees this
        sample = new Sample { Value = 999 }; // only this local copy points at the new object
        Console.WriteLine($"Inside ChangeObjectByValue: sample.Value = {sample.Value}");
    }

    private static void ChangeObjectByRef(ref Sample sample)
    {
        sample = new Sample { Value = 200 }; // the caller's variable now points at the new object
        Console.WriteLine($"Inside ChangeObjectByRef: sample.Value = {sample.Value}");
    }

    /// <summary>Q3: Read four numbers and return the sum of the first two and the subtraction of the last two.</summary>
    private static void Task03FourParameters()
    {
        Console.WriteLine("=== Q3: Four parameters -> summation and subtraction ===");

        var a = ReadInt("Enter the first number:  ");
        var b = ReadInt("Enter the second number: ");
        var c = ReadInt("Enter the third number:  ");
        var d = ReadInt("Enter the fourth number: ");

        var (sum, difference) = SumAndSubtract(a, b, c, d);

        Console.WriteLine($"Sum of {a} and {b} = {sum}");
        Console.WriteLine($"Subtraction of {c} and {d} = {difference}");
    }

    private static (int Sum, int Difference) SumAndSubtract(int a, int b, int c, int d) =>
        (a + b, c - d);

    /// <summary>Q4: Sum the individual digits of a number (25 -> 2 + 5 = 7).</summary>
    private static void Task04DigitSum()
    {
        Console.WriteLine("=== Q4: Sum of the digits of a number ===");

        var number = ReadInt("Enter a number: ");

        Console.WriteLine($"The sum of the digits of the number {number} is: {SumOfDigits(number)}");
    }

    private static int SumOfDigits(int number)
    {
        number = Math.Abs(number);
        var sum = 0;

        while (number > 0)
        {
            sum += number % 10; // take the last digit
            number /= 10;      // drop the last digit
        }

        return sum;
    }

    /// <summary>Q5: IsPrime returns true for a number greater than 1 with no divisor other than 1 and itself.</summary>
    private static void Task05IsPrime()
    {
        Console.WriteLine("=== Q5: IsPrime ===");

        var number = ReadInt("Enter an integer: ");

        Console.WriteLine($"{number} {(IsPrime(number) ? "is prime" : "is not prime")}");
    }

    private static bool IsPrime(int number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number == 2)
        {
            return true;
        }

        if (number % 2 == 0)
        {
            return false;
        }

        for (var divisor = 3; divisor * divisor <= number; divisor += 2)
        {
            if (number % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Q6: Return both min and max of an array through ref parameters.</summary>
    private static void Task06MinMaxArray()
    {
        Console.WriteLine("=== Q6: MinMaxArray using reference parameters ===");

        var length = ReadInt("How many numbers? ");
        if (length <= 0)
        {
            Console.WriteLine("The array must contain at least one number.");
            return;
        }

        var numbers = new int[length];
        for (var i = 0; i < numbers.Length; i++)
        {
            numbers[i] = ReadInt($"Number {i + 1}: ");
        }

        var min = 0;
        var max = 0;
        MinMaxArray(numbers, ref min, ref max);

        Console.WriteLine($"Array: [{string.Join(", ", numbers)}]");
        Console.WriteLine($"Minimum = {min}");
        Console.WriteLine($"Maximum = {max}");
    }

    private static void MinMaxArray(int[] numbers, ref int min, ref int max)
    {
        if (numbers is null || numbers.Length == 0)
        {
            throw new ArgumentException("The array must contain at least one number.", nameof(numbers));
        }

        min = numbers[0];
        max = numbers[0];

        foreach (var number in numbers)
        {
            if (number < min)
            {
                min = number;
            }

            if (number > max)
            {
                max = number;
            }
        }
    }

    /// <summary>Q7: Factorial with a loop instead of recursion.</summary>
    private static void Task07IterativeFactorial()
    {
        Console.WriteLine("=== Q7: Iterative factorial ===");

        var number = ReadInt("Enter a non-negative integer: ");

        if (number < 0)
        {
            Console.WriteLine("Factorial is only defined for non-negative numbers.");
            return;
        }

        Console.WriteLine($"{number}! = {Factorial(number)}");
    }

    private static long Factorial(int number)
    {
        if (number < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Factorial is only defined for non-negative numbers.");
        }

        long result = 1;
        for (var i = 2; i <= number; i++)
        {
            result *= i;
        }

        return result;
    }

    /// <summary>Q8: Strings are immutable, so ChangeChar builds and returns a new string.</summary>
    private static void Task08ChangeChar()
    {
        Console.WriteLine("=== Q8: ChangeChar ===");

        var text = ReadText("Enter a string:            ");
        var index = ReadInt("Enter a position (0-based): ");
        var newChar = ReadChar("Enter the new letter:      ");

        if (index < 0 || index >= text.Length)
        {
            Console.WriteLine($"The position must be between 0 and {text.Length - 1}.");
            return;
        }

        Console.WriteLine($"Before: {text}");
        Console.WriteLine($"After:  {ChangeChar(text, index, newChar)}");
    }

    private static string ChangeChar(string text, int index, char newChar)
    {
        if (text is null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        if (index < 0 || index >= text.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "The position must be inside the string.");
        }

        var characters = text.ToCharArray();
        characters[index] = newChar;
        return new string(characters);
    }

    // ==================== Enum and Struct ====================

    /// <summary>Q9: Print every member of the WeekDays enum.</summary>
    private static void Task09WeekDays()
    {
        Console.WriteLine("=== Q9: WeekDays enum ===");

        foreach (WeekDays day in Enum.GetValues<WeekDays>())
        {
            Console.WriteLine($"{(int)day}: {day}");
        }
    }

    /// <summary>Q10: An array of three Person structs, populated with data and displayed.</summary>
    private static void Task10PersonArray()
    {
        Console.WriteLine("=== Q10: Array of three Person structs ===");

        var people = new[]
        {
            new PersonForArray("Ahmed", 25),
            new PersonForArray("Nour", 31),
            new PersonForArray("Ibrahim", 22)
        };

        for (var i = 0; i < people.Length; i++)
        {
            Console.WriteLine($"Person {i + 1}: Name = {people[i].Name}, Age = {people[i].Age}");
        }
    }

    /// <summary>Q11: Read a season name and show its month range. Parsing ignores letter case.</summary>
    private static void Task11Season()
    {
        Console.WriteLine("=== Q11: Season enum and month range ===");

        Console.Write("Enter a season name (Spring, Summer, Autumn, Winter): ");
        var input = Console.ReadLine();

        if (!Enum.TryParse(input, ignoreCase: true, out Season season))
        {
            Console.WriteLine($"'{input}' is not one of the four seasons.");
            return;
        }

        var range = season switch
        {
            Season.Spring => "March to May",
            Season.Summer => "June to August",
            Season.Autumn => "September to November",
            Season.Winter => "December to February",
            _ => throw new ArgumentOutOfRangeException(nameof(season))
        };

        Console.WriteLine($"{season}: {range}");
    }

    /// <summary>Q12: [Flags] permissions can be combined, added, removed and tested.</summary>
    private static void Task12Permissions()
    {
        Console.WriteLine("=== Q12: Permissions flags enum ===");

        var permissions = Permissions.Read | Permissions.Write;
        Console.WriteLine($"Start:                 {permissions}");

        permissions |= Permissions.Execute;
        Console.WriteLine($"After adding Execute:  {permissions}");

        permissions &= ~Permissions.Write;
        Console.WriteLine($"After removing Write:  {permissions}");

        Console.WriteLine($"Has Read?    {permissions.HasFlag(Permissions.Read)}");
        Console.WriteLine($"Has Write?   {permissions.HasFlag(Permissions.Write)}");
        Console.WriteLine($"Has Delete?  {permissions.HasFlag(Permissions.Delete)}");
        Console.WriteLine($"Has Execute? {permissions.HasFlag(Permissions.Execute)}");
    }

    /// <summary>Q13: Check whether the entered colour names one of the three primary colours.</summary>
    private static void Task13Colors()
    {
        Console.WriteLine("=== Q13: Colors enum ===");

        Console.Write("Enter a colour name (Red, Green, Blue): ");
        var input = Console.ReadLine();

        if (Enum.TryParse(input, ignoreCase: true, out Colors color))
        {
            Console.WriteLine($"'{color}' is a primary color.");
        }
        else
        {
            Console.WriteLine($"'{input}' is not a primary color.");
        }
    }

    /// <summary>Q14: Read two 2D points and calculate the distance between them.</summary>
    private static void Task14PointDistance()
    {
        Console.WriteLine("=== Q14: Point struct and distance ===");

        var x1 = ReadDouble("Enter X of point 1: ");
        var y1 = ReadDouble("Enter Y of point 1: ");
        var x2 = ReadDouble("Enter X of point 2: ");
        var y2 = ReadDouble("Enter Y of point 2: ");

        var first = new Point(x1, y1);
        var second = new Point(x2, y2);

        Console.WriteLine($"Point 1 = ({first.X}, {first.Y})");
        Console.WriteLine($"Point 2 = ({second.X}, {second.Y})");
        Console.WriteLine($"Distance = {Distance(first, second):F2}");
    }

    private static double Distance(Point a, Point b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    /// <summary>Q15: Read three persons and display the name and age of the oldest one.</summary>
    private static void Task15OldestPerson()
    {
        Console.WriteLine("=== Q15: Oldest of three persons ===");

        var people = new PersonForOldest[3];

        for (var i = 0; i < people.Length; i++)
        {
            Console.WriteLine($"--- Person {i + 1} ---");
            var name = ReadText("Name: ");
            var age = ReadInt("Age:  ");
            people[i] = new PersonForOldest(name, age);
        }

        var oldest = people[0];
        foreach (var person in people)
        {
            if (person.Age > oldest.Age)
            {
                oldest = person;
            }
        }

        Console.WriteLine($"Oldest person: Name = {oldest.Name}, Age = {oldest.Age}");
    }

    // ==================== Shared input helpers ====================

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid integer.");
        }
    }

    private static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid number (for example 3.5).");
        }
    }

    private static char ReadChar(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
            {
                return input[0];
            }

            Console.WriteLine("Please enter a character.");
        }
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("Please enter some text.");
        }
    }
}
