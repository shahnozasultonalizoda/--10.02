//Task1

// void Increment(int number)
// {
//     for (int i = number; i >= 1; i--)
//     {
//         Console.Write(i+" ");
//     }
// }

// int num =10;
// Increment(num);


//Task2

// void Increment(int number)
// {
//     for (int i = 1; i <=number; i++)
//     {
//         Console.Write(i+" ");
//     }
// }

// int num =10;
// Increment(num);

//Task3

// void Increment(int number)
// {
//     for(int i=number; i>0; i/=10)
//     {
//       Console.Write(i%10)  ;
//     }
// }

// int num = 811;
// Increment(num);


//Task3

// void PrintStars(int n)
// {
//     for(int i=0; i<n; i++)
//     {
//         Console.Write('*');
//     }
// }
// int num =5;
// PrintStars(num);


//Task4

// void PrintSquare(int n)
// {
//     for(int i=0; i<n; i++)
//     {
//         for(int j=1; j<n; j++){
//             Console.Write('*');
//         }

//         Console.WriteLine('*');

//     }
// }
// int num = 4;
// PrintSquare(num);

//Task5

// void PrintRectangle(int width, int height)
// {

//     for (int j = 0; j < height; j++)
//     {
//         for (int i = 1; i < width; i++)
//         {
//             Console.Write('*');
//         }

//         Console.WriteLine('*');
//     }
// }

// int num1 = 17;
// int num2 = 3;
// PrintRectangle (num1 , num2);


//Task6
// void PrintStars(int n)
// {
//     for(int i=0; i<n; i++)
//     {
//         for(int j=0; j<i; j++)
//         {
//             Console.Write("*");
//         }

//         Console.WriteLine("*");
//     }
// }
// int num =4;
// PrintStars( num);


//Task7

//     void PrintSpaces(int size)
//     {
//         for (int i = 0; i < size; i++)
//             Console.Write(' ');
//     }

//      void PrintStars(int n)
//     {
//         for (int i = 0; i < n; i++)
//             Console.Write('*');
//     }

//      void PrintRightTriangle(int size)
//     {
//         for (int i = 1; i <= size; i++)
//         {
//             PrintSpaces(size - i);
//             PrintStars(i);
//             Console.WriteLine();
//         }
//     }

// int num =4;
// PrintRightTriangle(num);



// 5 sec2
// void PrintRightTriangle(int a)
// {
//     int b = a;
//     for (int i = 1; i <= a; i++)
//     {
//         b= b-1;
//         for (int k = b; k > 0; k--)
//         {
//             System.Console.Write(" ");
//         }
//         for (int j = 1; j < i; j++)
//         {
//             System.Console.Write("*");
//         }
//         System.Console.WriteLine("*");
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// PrintRightTriangle(a);



// void Tree(int a)
// {
//     int b = a;
//     for (int i = 1; i <= a; i++)
//     {
//         b = b - 1;
//         for (int j = b; j > 0; j--)
//         {
//             System.Console.Write(" ");
//         }
//         for (int k = 1; k < i; k++)
//         {
//             if (k >= 1) { System.Console.Write("*"); }
//             System.Console.Write("*");
//         }
//         System.Console.WriteLine("*");
//     }
//     int c = a - 2;
//     for (int j = 1; j <= 2; j++)
//     {
//         for (int i = 1; i <= c; i++)
//         {
//             System.Console.Write(" ");
//         }
//         for (int k = 1; k < 3; k++)
//         {
//             System.Console.Write("*");
//         }
//         System.Console.WriteLine("*");
//     }
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Tree(a);


// HomeTask
//Task1

// int a = Convert.ToInt32(Console.ReadLine());
// int cnt = 0; 
// for(int i=a; i>0; i /= 10)
// {
//     int c = i % 10;
//     if(c%2==0) cnt++;
// }

// Console.WriteLine("Even:"+cnt);

//  cnt = 0; 
// for(int i=a; i>0; i /= 10)
// {
//     int d = i % 10;
//     if(d%2!=0) cnt++;
// }

// Console.WriteLine("Odd:"+cnt);

//  cnt = 0; 
// for(int i=a; i>0; i /= 10)
// {    
//     cnt++;
// }

// Console.WriteLine("Digit:"+cnt);

// int sum =0;
// for(int i=a; i>0; i /= 10)

// {
//     sum+=i%10;
// }

// Console.WriteLine("Sum:"+sum);



// 1
// void Nums(int a)
// {
//     int ev = 0, od = 0, dig = 0, sum = 0;
//     for(int i=a; i>0; i/=10)
//     {
//         if((i%10) %2 == 0) ev++;
//         if((i%10) %2 != 0) od++;
//         dig++;
//         sum+=i%10;
//     }
//     System.Console.WriteLine("Even:"+ev);
//     System.Console.WriteLine("Odd:"+od);
//     System.Console.WriteLine("Digit:"+dig);
//     System.Console.WriteLine("Sum:"+sum);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Nums(a);



//Task2

// void Add(int a, int b)
// {
//     Console.WriteLine("Add:"+(a+b));
// }

// void Subtract(int a, int b)
// {
//     Console.WriteLine("Subtract:"+ (a-b));
// }

// void Multiply(int a, int b)
// {
//     Console.WriteLine("Multiply:"+a*b);
// }
// void Division(int a, int b)
// {
//     Console.WriteLine("Division:"+a/b);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// Add(a,b);
// Subtract(a,b);
// Multiply(a,b);
// Division(a,b);


//Task3
// void minmax(int a)
// {
//     int max=int.MinValue;  int min=int.MaxValue;
//     for(int i=a; i>0; i /= 10)
//     {
//         if(i%10>max) max=i%10;
//         if(i%10<min) min=i%10;
//     }
//     Console.WriteLine(min+" + "+max+" = "+(min+max));
// }
// int a =Convert.ToInt32(Console.ReadLine());
// minmax(a);

//Task4


// void Pow(int x, int y)
// {
//     int result = 1;

//     for (int i = 0; i < y; i++)
//         result *= x;

//     Console.WriteLine(result);
// }

//     int x = Convert.ToInt32(Console.ReadLine());
//     int y = Convert.ToInt32(Console.ReadLine());

//     Pow(x, y);

//Task5

// void Swap(ref int a, ref int b)
// {
//     int c = a;
//     a=b;
//     b=c;
//     Console.WriteLine(a+"  "+b);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// Swap(ref a,ref b);


//Task7

//Task6

// void Divisors(int x)
// {
//     for(int i=1; i<=x; i++)
//     {
//         if(x%i==0)
//         Console.Write(i+" ");
//     }
// }
// int a =Convert.ToInt32(Console.ReadLine());
// Divisors(a);

//Task8

// void MinNumber(int a, int b, int c, int d)
// {
//     int min=int.MaxValue;
//     if(a<b && a<c &&a<d) min=a;
//     if(b<a && b<c && b<d) min=b;
//     if(c<a && c<b && c<d) min=c;
//     if(d<a && d<b && d<c) min=d;
//     Console.WriteLine(min);
// }
// int a =Convert.ToInt32(Console.ReadLine());
// int b =Convert.ToInt32(Console.ReadLine());
// int c =Convert.ToInt32(Console.ReadLine());
// int d =Convert.ToInt32(Console.ReadLine());
// MinNumber(a,b,c,d);


//Task9

// void MinNumber(int a, int b)
// {
//     int min=int.MaxValue;
//     if(a<b) min=a;
//     if(b<a) min=b;

//     Console.WriteLine(min);
// }
// int a =Convert.ToInt32(Console.ReadLine());
// int b =Convert.ToInt32(Console.ReadLine());

// MinNumber(a,b);

//Task10

// void MaxNumber(int a, int b)
// {
//     int max=int.MinValue;
//     if(a>b) max=a;
//     if(b>a) max=b;

//     Console.WriteLine(max);
// }
// int a =Convert.ToInt32(Console.ReadLine());
// int b =Convert.ToInt32(Console.ReadLine());

// MaxNumber(a,b);








