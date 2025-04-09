//Console.WriteLine("Give Any Number");
//int number = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("Write ANnother Number");
//int number2 = Convert.ToInt32(Console.ReadLine());
//Console.WriteLine("1. Addition");
//Console.WriteLine("2. Subtraction");
//Console.WriteLine("3. Multiplication");
//Console.WriteLine("4. Division");
//Console.WriteLine("5. Modulus");
//Console.WriteLine("6. Power");
//Console.WriteLine("7. Square Root");
//Console.WriteLine("8. Factorial");
//Console.WriteLine("Select an operation (1-6)");
//int operation = Convert.ToInt32(Console.ReadLine());

//switch (operation)
//{
//    case 1:
//        Console.WriteLine("Addition: " + (number + number2));
//        break;
//    case 2:
//        Console.WriteLine("Subtraction: " + (number - number2));
//        break;
//    case 3:
//        Console.WriteLine("Multiplication: " + (number * number2));
//        break;
//    case 4:
//        if (number2 != 0)
//            Console.WriteLine("Division: " + (number / number2));
//        else
//            Console.WriteLine("Cannot divide by zero");
//        break;
//    case 5:
//        Console.WriteLine("Modulus: " + (number % number2));
//        break;
//    case 6:
//        Console.WriteLine("Power: " + Math.Pow(number, number2));
//        break;
//    case 7:
//        if (number >= 0)
//            Console.WriteLine("Square Root: " + Math.Sqrt(number));
//        else
//            Console.WriteLine("Cannot calculate square root of a negative number");
//        break;
//    case 8:
//        int factorial = 1;
//        for (int i = 1; i <= number; i++)
//            factorial *= i;
//        Console.WriteLine("Factorial: {0}", factorial);
//        break;
//    default:
//        Console.WriteLine("Invalid operation");
//        break;
//}




//Console.WriteLine("Thank you");
//Console.WriteLine("Write Your Favorite Color");
//string favorite = Console.ReadLine();
//if (favorite != null)
//{
//    Console.WriteLine($"Your favorite Color: {favorite}");
//}
//Console.WriteLine("Enter the start of the range:");
//int start = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter the end of the range:");
//int end = Convert.ToInt32(Console.ReadLine());

//// Create an empty list of prime numbers
//List<int> primeNumbers = new List<int>();

//// Find prime numbers in the specified range
//for (int i = start; i <= end; i++)
//{
//    if (i < 2) continue; // Skip numbers less than 2, as they are not prime

//    bool isPrime = true;
//    for (int j = 2; j <= Math.Sqrt(i); j++) // Check divisibility up to the square root of i
//    {
//        if (i % j == 0)
//        {
//            isPrime = false;
//            break;
//        }
//    }
//    if (isPrime)
//    {
//        primeNumbers.Add(i);
//    }
//}

//// Output the prime numbers
//Console.WriteLine("Prime Numbers are: " + string.Join(", ", primeNumbers));
//Console.ReadLine();

