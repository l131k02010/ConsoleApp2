//Console.Write("შეიყვანეთ პირველი რიცხვი: ");
//double num1 = Convert.ToDouble(Console.ReadLine());

//Console.Write("შეიყვანეთ მოქმედება (+, -, *, /): ");
//string op = Console.ReadLine();

//Console.Write("შეიყვანეთ მეორე რიცხვი: ");
//double num2 = Convert.ToDouble(Console.ReadLine());

//double result = 0;
//bool isValid = true;

//switch (op)
//{
//    case "+":
//        result = num1 + num2;
//        break;
//    case "-":
//        result = num1 - num2;
//        break;
//    case "*":
//        result = num1 * num2;
//        break;
//    case "/":
//        if (num2 != 0)
//        {
//            result = num1 / num2;
//        }
//        else
//        {
//            Console.WriteLine("შეცდომა: ნულზე გაყოფა არ შეიძლება!");
//            isValid = false;
//        }
//        break;
//    default:
//        Console.WriteLine("შეცდომა: არასწორი მოქმედება!");
//        isValid = false;
//        break;
//}

//if (isValid)
//{
//    Console.WriteLine($"\nშედეგი: {num1} {op} {num2} = {result}");
//}

//Console.WriteLine("\nდააჭირეთ ნებისმიერ ღილაკს დასახურად...");
//Console.ReadKey();


using System;
using System.Collections.Generic;

List<int> numbers = new List<int>();
Random random = new Random();

for (int i = 0; i < 284; i++)
{
    numbers.Add(random.Next(1, 101));
}

double sum = 0;
for (int i = 0; i < numbers.Count; i++)
{
    sum += numbers[i]; 
}

double average = sum / numbers.Count;

Console.WriteLine($"ლისტში არსებული ელემენტების რაოდენობა: {numbers.Count}");
Console.WriteLine($"ციფრების ჯამი: {sum}");
Console.WriteLine($"ციფრების საშუალო: {average:F2}"); 

Console.ReadKey();