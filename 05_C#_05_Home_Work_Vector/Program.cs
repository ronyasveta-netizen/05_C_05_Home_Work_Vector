

using _05_C__05_Home_Work_Vector;
using System.Numerics;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        MyVector myVector1 = new MyVector();
        Console.WriteLine(myVector1);
        Console.WriteLine();
        MyVector myVector2 = new MyVector(2,3);
        double leghtV2 =myVector2.leghthMyVector;
        Console.WriteLine($"Leght vector {myVector2} = {leghtV2}");
        Console.WriteLine();
        myVector1[0] = 5;
        myVector1[1] = 8;
        Console.WriteLine($"myVector1 --> {myVector1}");
        Console.WriteLine();
        Console.WriteLine($"Vector * numb    --> { myVector2 * 2 }");
        Console.WriteLine($"numb * Vector    --> { 2 * myVector2  }");
        Console.WriteLine($"{myVector1} * {myVector2} = { myVector1 * myVector2  }");
        Console.WriteLine($"{myVector1} == {myVector2} = { myVector1 == myVector2  }");
        Console.WriteLine($"{myVector1} != {myVector2} = { myVector1 != myVector2  }");
        Console.WriteLine($"myVector1 --> {myVector1}");
        Console.WriteLine($"myVector1 --> {myVector1++}");
        Console.WriteLine($"myVector1 --> {myVector1}");
        Console.WriteLine($"myVector1 --> {++myVector1}");
        Console.WriteLine($"myVector1 --> {myVector1}");
        Console.WriteLine($"Unar -    --> {-myVector1}");

        Console.WriteLine($"Double --> {(double)myVector2}");







    }
}