//#region Tapsiriq 1

//using System.Globalization;

//int totalLegs = 64;
//int rabbits;
//int geese;
//int rabbitLegs;
//int remainingLegs;


//for (rabbits = 1; rabbits <= totalLegs / 4; rabbits++)
//{
//    rabbitLegs = rabbits * 4;
//    remainingLegs = totalLegs - rabbitLegs;

//    if (remainingLegs >= 2 && remainingLegs % 2 == 0)
//    { 
//        geese = remainingLegs / 2;
//        Console.WriteLine($"Geese: {geese}, Rabbits: {rabbits}");
//    }
//}
//#endregion

#region Tapsiriq 2

//#region Tapsiriq 2
//Console.Write("Type your number: ");
//int n = int.Parse(Console.ReadLine());
//int original = n;
//int digitMultiply = 1;

//while (n > 0)
//{
//    int digit = n % 10;
//    digitMultiply *= digit;
//    n /= 10;
//}
//Console.WriteLine($"{original} = {string.Join("*", original.ToString().ToCharArray())} = {digitMultiply}");
#endregion


#region Tapsiriq 3
//Console.Write("Type the price: ");
//int n = int.Parse(Console.ReadLine());

//int man = n / 100;
//int qep = n % 100;

//Console.WriteLine($"{man} man. {qep} qep");
#endregion

#region Tapsiriq 4

//do
//{
//    Console.Write("Type your number: ");
//    int n = int.Parse(Console.ReadLine());
//    int digitZero = 0;

//    if (n < 9)
//        Console.WriteLine("Type a number greater than 9");

//    else
//    {
//        for (int i = 0; n > 0; i++)
//        {
//            if (n % 10 == 0)
//                digitZero++;
//            n /= 10;


//        }
//        Console.WriteLine(digitZero);

//    }
//}while (true);
#endregion

#region Tapsiriq 5

//Console.Write("Type a 5-digit number: ");
//int n = int.Parse(Console.ReadLine());

//int firstTwo = n / 1000;
//int lastTwo = n % 100;

//Console.WriteLine($"M = {n}");
//Console.WriteLine($"N = {firstTwo}{lastTwo}");
#endregion

#region Tapsiriq 6
//Console.Write("Type number 1: ");
//int a = int.Parse(Console.ReadLine());
//Console.Write("Type number 2: ");
//int b = int.Parse(Console.ReadLine());

//for (int i = a; i <= b; i++)
//{
//    int lastDigit = i % 10;
//    Console.Write(lastDigit + " ");
//}
#endregion


#region Tapsiriq 7
//Console.Write("Type a number: ");
//int n = int.Parse(Console.ReadLine());
//int smallestDigit = 9;
//int biggestDigit = 0;

//while (n > 0)
//{
//    int digit = n % 10;
//    n /= 10;
//    smallestDigit = Math.Min(smallestDigit, digit);
//    biggestDigit  = Math.Max(biggestDigit, digit);
   
//}
//Console.WriteLine(smallestDigit + " & " + biggestDigit);
#endregion

