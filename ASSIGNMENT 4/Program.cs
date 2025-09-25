namespace ASSIGNMENT_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no.
            //****************************************************************
            //Console.WriteLine("Enter Number : ");
            //int .TryParse(Console.ReadLine()??"0", out int number);
            //if (number % 3 == 0 && number % 4 == 0)
            //{
            //    Console.WriteLine("Yes");
            //}
            //else
            //{
            //    Console.WriteLine("No");
            //}
            #endregion
            #region Q2
            // Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive.
            //****************************************************************
            //Console.WriteLine("Enter An Integer Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int number);
            //if (number<0)
            //{
            //    Console.WriteLine("Negative");
            //}
            //else
            //{
            //    Console.WriteLine("Positive");
            //}
            #endregion
            #region Q3
            //Write a program that takes 3 integers from the user then prints the max element and the min element.
            //****************************************************************
            //Console.Write("Enter Number 1 : ");
            //int .TryParse(Console.ReadLine()??"0", out int num1);//7

            //Console.Write("Enter Number 2 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int num2);//5

            //Console.Write("Enter Number 3 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int num3);//8
            //int max=num1, min=num1;

            //if (num1 < num2 && num2 > num3)
            //{
            //    max = num2;
            //}
            //else if (num1 < num3 && num3 > num2)
            //{
            //    max = num3;
            //}

            //if (num1 > num2 && num2 < num3)
            //{
            //    min = num2;
            //}
            //else if (num1 > num3 && num3 < num2)
            //{
            //    min = num3;
            //}

            ////Another solution
            //max =Math.Max(num1, Math.Max(num2, num3));
            //min=Math.Min(num1, Math.Min(num2, num3));

            //Console.WriteLine($"Max is : {max}");
            //Console.WriteLine($"Min is : {min}");

            #endregion
            #region Q4
            // Write a program that allows the user to insert an integer number then check If a number is even or odd.

            //* ***************************************************************
            //Console.WriteLine("Enter Number To Check Even Or Odd : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int number);
            //if (number % 2 == 0)
            //{
            //    Console.WriteLine("Even");
            //}
            //else
            //{
            //    Console.WriteLine("Odd");
            //}
            #endregion
            #region Q5
            //Write a program that takes character from the user then if it is a vowel chars (a,e,I,o,u)
            //then print (vowel) otherwise print (consonant)
            //****************************************************************
            //Console.WriteLine("Enter Character : ");
            //char.TryParse(Console.ReadLine() ?? "a", out char ch);
            //char[] vowels = { 'a', 'e', 'i', 'o', 'u'};
            //if (vowels.Contains(char.ToLower(ch)))
            //{
            //    Console.WriteLine("Vowel");
            //}
            //else
            //{
            //    Console.WriteLine("Consonant");
            //}
            #endregion
            #region Q6
            // Write a program that allows the user to insert an integer then print all numbers between 1 to that number
            //****************************************************************
            //Console.WriteLine("Enter integer Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int number);
            //for(int i=1;i<=number; i++)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion
            #region Q7
            //7- Write a program that allows the user to insert an integer then print a multiplication table up to 12
            //****************************************************************
            //Console.WriteLine("Enter Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int number);
            //for (int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine($"{i} * {number} = {i * number}");
            //}
            #endregion
            #region Q8
            //Write a program that allows to user to insert number then print all even numbers between 1 to this number
            //****************************************************************
            //Console.WriteLine("Enter Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int number);
            //Console.WriteLine($"Even Numbers Between 1 and {number} are : ");
            //for (int i=2;i<=number;i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion
            #region Q9
            //Write a program that takes two integers then prints the power.
            //****************************************************************
            //Console.WriteLine("Enter Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int num);

            //Console.WriteLine("Enter Power : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int pow);

            //int result = 1;
            //for(int i=1;i<=pow;i++)
            //{
            //    result *= num;
            //}
            //Console.WriteLine($"{num} ^ {pow} = {result}");

            #endregion
            #region Q10

            //Write a program to enter marks of five subjects and calculate total, average and percentage.
            //****************************************************************
            //Console.WriteLine("Enter Marks of five subjects : ");
            //int sum = 0;
            //for (int i = 1; i <= 5; i++)
            //{
            //    Console.Write($"Enter mark of subject {i} : ");
            //    int.TryParse(Console.ReadLine() ?? "0", out int number);
            //    sum += number;
            //}
            //Console.WriteLine($"Avg = {sum/5}");
            //Console.WriteLine($"Percentage= {sum/5}%");


            #endregion
            #region Q11
            //Write a program to input the month number and print the number of days in that month.
            //****************************************************************
            //Console.WriteLine("Enter Month : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int month);
            //int days = month switch 
            //{
            //    1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
            //    4 or 6 or 9 or 11 => 30,
            //    2 => 28,
            //    _ => 0
            //} ;
            //Console.WriteLine($"Days In Month {month} = {days}");
            #endregion
            #region Q12
            //12- Write a program to create a Simple Calculator.
            //****************************************************************
            //Console.WriteLine("Enter number 1 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int num1);

            //Console.WriteLine("Enter number 2 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int num2);

            //Console.WriteLine("Enter Operation (+,-,*,/) : ");
            //char.TryParse(Console.ReadLine() ?? "+", out char op);

            //switch (op)
            //{
            //    case '+':
            //        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            //        break;
            //    case '-':
            //        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            //        break;
            //    case '*':
            //        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
            //        break;
            //    case '/':
            //        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid Operation");
            //        break;
            //}

            #endregion
            #region Q13
            //Write a program to allow the user to enter a string and print the REVERSE of it.
            //****************************************************************
            //Console.WriteLine("Enter String : ");
            //string str = Console.ReadLine(),reversed="";
            //for (int i = str.Length - 1; i >= 0; i--)
            //{
            //    reversed += str[i];
            //}
            //Console.WriteLine($"Reversed String is {reversed}" );
            #endregion
            #region Q14
            //Write a program to allow the user to enter int and print the REVERSED of it.
            //****************************************************************
            //Console.WriteLine("Enter Int Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int number);//123
            //while(number!=0)
            //{
            //    int dig = number % 10;//123%10=3  12%10=2  1%10=1
            //    number /= 10;//123/10=12  12/10=1  1/10=0
            //    Console.Write(dig);

            //}

            #endregion
            #region Q15
            // Write a program in C# Sharp to find prime numbers within a range of numbers.
            //****************************************************************
            //Console.WriteLine("Input starting number of range : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int st);

            //Console.WriteLine("Input ending number of range : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int end);

            //Console.WriteLine($"The prime number between {st} and {end} are : ");
            //bool flag = true;
            //for (int i=st;i<=end;i++)
            //{
            //    flag = true;
            //    for(int j=2;j<=Math.Sqrt(i);j++)
            //    {
            //        if(i%j==0)
            //        {
            //            flag = false;
            //            break;
            //        }
            //    }
            //    if (flag)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion
            #region Q16
            // Write a program in C# Sharp to convert a decimal number into binary without using an array.
            //****************************************************************
            //Console.WriteLine("Enter Number : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int num);
            //string result="";
            //while (num != 0) 
            //{
            //    result += (num %2 == 0) ? "0" : "1";
            //    num = num / 2;
            //}
            //Console.Write($"The Binary of {num} is ");
            //for(int i=result.Length-1;i>=0;i--)
            //{
            //    Console.Write(result[i]);
            //}
            #endregion
            #region Q17
            ////Create a program that asks the user to input three points (x1, y1), (x2, y2), and (x3, y3),
            ////and determines whether these points lie on a single straight line
            ////****************************************************************
            //Console.WriteLine("Enter Point 1 : ");     //(0,0)
            //Console.Write("Enter x1 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int x1);
            //Console.Write("Enter y1 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int y1);

            //Console.WriteLine("\nEnter Point 2 : ");   //(4,0)
            //Console.Write("Enter x2 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int x2);
            //Console.Write("Enter y2 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int y2);

            //Console.WriteLine("\nEnter Point 3 : ");   //(2,3)
            //Console.Write("Enter x3 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int x3);
            //Console.Write("Enter y3 : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int y3);

            //double m1 = (y2 - y1) / (x2 - x1);
            //double m2 = (y1 - y3) / (x1 - x3);
            //if (Math.Abs(m1) == Math.Abs(m2))
            //{
            //    Console.WriteLine(" lie on a single straight line");
            //}
            //else
            //{
            //    Console.WriteLine("NOT");
            //}
            #endregion
            #region Q18
            //Worker efficiency 
            //****************************************************************
            //Console.WriteLine("Enter Number of hours : ");
            //decimal.TryParse(Console.ReadLine() ?? "0", out decimal hours);
            //switch (hours)
            //{
            //    case >=2 and <3 :
            //        Console.WriteLine("highly efficient.");
            //        break;
            //    case >=3 and <4 :
            //        Console.WriteLine("instructed to increase their speed. \r\n");
            //        break;
            //    case >=4 and <5 :
            //        Console.WriteLine(" provided with training to enhance the speed.");
            //        break;
            //    default:
            //        Console.WriteLine("leave the company");
            //        break;

            //}

            #endregion
            #region Q19
            //Write a program that prints an identity matrix using for loop,
            //in other words takes a value n from the user and shows the identity table of size n * n.
            //****************************************************************
            //Console.WriteLine("Enter Number N : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int n);
            //for (int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (i == j)
            //        {
            //            Console.Write("1 ");
            //        }
            //        else
            //        {
            //            Console.Write("0 ");
            //        }
            //    }
            //    Console.WriteLine();
            //}
            #endregion
            #region Q20
            // Write a program in C# Sharp to find the sum of all elements of the array.
            //****************************************************************
            //Console.WriteLine("Enter Size of array : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int size);
            //int sum = 0;
            //int [] arr = new int[size];
            //Console.Write($"Enter Elements : \n");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine() ?? "0", out arr[i]);
            //    sum += arr[i];
            //}
            //Console.WriteLine($"Sum = {sum}");

            #endregion
            #region Q21
            // Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.
            //****************************************************************

            //int[] arr1 = { 1, 3, 4, 7, 10 };
            //int[] arr2 = { 2, 5, 6, 8, 9 };
            //int[] merged = new int[arr1.Length * 2];
            //int p1 = 0, p2 = 0, p3 = 0;
            //while (p1 < arr1.Length && p2 < arr2.Length)
            //{
            //    if (arr1[p1] < arr2[p2])
            //    {
            //        merged[p3++] = arr1[p1++];
            //    }
            //    else
            //    {
            //        merged[p3++] = arr2[p2++];
            //    }
            //}

            //while (p1 < arr1.Length)
            //{
            //    merged[p3++] = arr1[p1++];
            //}

            //while (p2 < arr2.Length)
            //{
            //    merged[p3++] = arr2[p2++];
            //}

            //Console.WriteLine("Merged Array:");
            //foreach (int num in merged)
            //{
            //    Console.Write(num + " ");
            //}
            #endregion
            #region Q22
            //  Write a program in C# Sharp to count the frequency of each element of an array
            //****************************************************************
            //Console.WriteLine("Enter Size of array : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int size);  
            //int[] arr=new int[size];
            //int[] fre= new int[109];
            //Console.Write($"Enter Elements : \n");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine() ?? "0", out arr[i]);
            //    fre[arr[i]]++;
            //}
            //Console.WriteLine("Frequencies : ");
            //for (int i = 0; i < size; i++)
            //{
            //    if (fre[arr[i]] != 0)
            //    {
            //        Console.WriteLine($"{arr[i]} : {fre[arr[i]]}");
            //        fre[arr[i]] = 0;
            //    }


            //}   
            #endregion
            #region Q23
            //  Write a program in C# Sharp to find maximum and minimum element in an array
            //****************************************************************
            //Console.WriteLine("Enter Size of array : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int size);
            //int[] arr = new int[size];
            //Console.Write($"Enter Elements : \n");
            //int min=int.MaxValue, max = int.MinValue;
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine() ?? "0", out arr[i]);
            //    if(arr[i] > max)
            //    {
            //        max = arr[i];
            //    }
            //    if (arr[i] < min)
            //    {
            //        min = arr[i];
            //    }
            //}
            //Console.WriteLine($"Max = {max}");
            //Console.WriteLine($"Min = {min}");
            #endregion
            #region Q24
            // Write a program in C# Sharp to find the second largest element in an array.
            //****************************************************************
            //    Console.WriteLine("Enter Size of array : ");
            //    int.TryParse(Console.ReadLine() ?? "0", out int size);
            //    int[] arr = new int[size];

            //    Console.Write($"Enter Elements : \n");
            //    int max = int.MinValue ,max2=int.MinValue;
            //    for (int i = 0; i < size; i++)
            //    {
            //        int.TryParse(Console.ReadLine() ?? "0", out arr[i]);
            //        if (arr[i] > max)
            //        {
            //            max = arr[i];
            //        }
            //    }
            //    foreach (int i in arr)
            //    {
            //        if (i > max2 && i != max)
            //            max2 = i;
            //    }
            //    Console.WriteLine($"Second Max element = {max2}");
            #endregion
            #region Q25
            //  write a program find the longest distance between Two equal cells
            //****************************************************************
            //Console.WriteLine("Enter Size of array : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int size);
            //int[] arr = new int[size];
            //int[] fre = new int[1009];
            //Console.Write($"Enter Elements : \n");
            //int cells = 0;
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine() ?? "0", out arr[i]);
            //}
            //for (int i = 0; i < size; i++)
            //{
            //    if (fre[arr[i]] == 0)
            //    {
            //        fre[arr[i]] = i + 1;
            //    }
            //    else
            //    {
            //        cells = (cells < Math.Abs(fre[arr[i]] - i)) ? Math.Abs(fre[arr[i]] - i) : cells;
            //    }
            //}
            //Console.WriteLine($"Cells = {cells}");

            #endregion
            #region Q26
            //  Given a list of space separated words, reverse the order of the words.
            //****************************************************************
            //Console.WriteLine("Enter String to reverse : ");
            //string str = Console.ReadLine() ?? "";
            //string[] words = str.Split(' ');
            //string reversed = "";
            //for (int i = words.Length - 1; i >= 0; i--)
            //{
            //    reversed += words[i]+" ";
            //}
            //Console.WriteLine(reversed);
            #endregion
            #region Q27
            //  Write a Program to Print One Dimensional Array in Reverse Order
            //****************************************************************
            //Console.WriteLine("Enter Size of array : ");
            //int.TryParse(Console.ReadLine() ?? "0", out int size);
            //int[] arr = new int[size];
            //Console.Write($"Enter Elements : \n");
            //for (int i = 0; i < size; i++)
            //{
            //    int.TryParse(Console.ReadLine() ?? "0", out arr[i]);
            //}
            //Console.WriteLine("Reversed Array : ");
            //for (int i = size - 1; i >= 0; i--)
            //{
            //    Console.Write(arr[i] + " ");
            //}


            #endregion

        }
    }
   
}
    

