using System.Numerics;

namespace dz1
{
    internal class Program
    {
        static void Main()
        {
            int[] newArray = new int[3] { 1, 2, 3 };
            Console.WriteLine("Array before reversing: ");
            for (int i = 0; i < newArray.Length; i++)
            {
                Console.Write(newArray[i]);
                Console.Write(" ");
            }
            Console.WriteLine();
            Array.Reverse(newArray);
            Console.WriteLine("Array after reversing: ");
            for (int i = 0; i < newArray.Length; i++)
            {
                Console.Write(newArray[i]);
                Console.Write(" ");
            }

            Console.WriteLine();
            Random random = new Random();

            int[] humanWeight = new int[12];

            for (int i = 0; i < humanWeight.Length; i++)
            {
                humanWeight[i] = random.Next(50, 120);
            }

            int maxWeight = humanWeight.Max();
            int minWeight = humanWeight.Min();

            if (maxWeight > 2 * minWeight)
            {
                Console.WriteLine(maxWeight + " больше в два раза чем " + minWeight);
            }
            else
            {
                Console.WriteLine(maxWeight + " не больше два раза чем " + minWeight);
            }

            Console.WriteLine();

            Console.Write("Write first number: ");
            int firstNumber = int.Parse(Console.ReadLine());
            Console.Write("Write second number: ");
            int secondNumber = int.Parse(Console.ReadLine());
            int firstLastNumber = firstNumber % 10;
            int secondLastNumber = secondNumber % 10;
            Console.WriteLine("Numbers before: " + firstNumber + " " + secondNumber);
            firstNumber -= firstLastNumber;
            firstNumber += secondLastNumber;
            secondNumber -= secondLastNumber;
            secondNumber += firstLastNumber;
            Console.WriteLine("Numbers after: " + firstNumber + " " + secondNumber);
            Console.WriteLine();

            Console.Write("Enter amount of 10 points cap: ");
            int cap10 = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Enter amount of 100 points cap: ");
            int cap100 = int.Parse(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Enter amount of 1000 points cap: ");
            int cap1000 = int.Parse(Console.ReadLine());

            int points = 0;

            while (cap10 != 0) {
                cap10--;
                points += 10;
            }
            while (cap100 != 0)
            {
                cap100--;
                points += 100;
            }
            while (cap1000 != 0)
            {
                cap1000--;
                points += 1000;
            }

            Console.WriteLine("Total amount of points from cap: " + points);

            Console.WriteLine();

            Console.Write("Earned by Vasya: ");
            decimal earned = decimal.Parse(Console.ReadLine());

            Console.Write("Added by parents: ");
            decimal added = decimal.Parse(Console.ReadLine());

            decimal summ = earned + added;

            Console.Write("Enter exchange rate: ");
            decimal grivnyaCost = decimal.Parse(Console.ReadLine());

            decimal euros = summ / grivnyaCost;
            Console.WriteLine("Vasya have a " + euros + "euros for trip");
            Console.WriteLine();

            Console.Write("Enter amount of citizens in the city: ");
            int citizensOnStart = int.Parse(Console.ReadLine());
            Console.Write("Enter % of increasing amount of citizens: ");
            int citizensPercent = int.Parse(Console.ReadLine());
            int years = 0;
            int citizens = citizensOnStart;
            while (citizens < citizensOnStart * 2)
            {
                citizens += (citizens * citizensPercent) / 100;
                years++;
            }

            Console.WriteLine("amount of citizens will be bigger in two times in " + years);
        }
    }
}
