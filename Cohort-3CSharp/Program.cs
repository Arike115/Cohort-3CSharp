//See https://aka.ms/new-console-template for more information
using Cohort_3CSharp;


//Operators.MyMethod();

////for
for (int i = 0; i <= 5; i++)
{
    Console.WriteLine("{0} attempt", i);

    if (i == 5)
        Console.WriteLine("your account has been blocked");
}


//do while
//initialization
int y = 0, n = 5, product;

//do
{
    product = n * y;
    Console.WriteLine("{0} * {1} = {2}", n, y, product);
    y++;//iterator
} while (y <= 15) ;//condition

//while
int x = 0;
while(x < 15)
{
    Console.WriteLine(x);
    x++;    
}


//statements
//conditional statement :if else,switch case
//conditional looping: while loop, for loop

//if
if (30 < 19)
    Console.WriteLine("the first value is greater");


if (89 == 45)
{
    Console.WriteLine();
}
else if (30 > 30)
{
    Console.WriteLine("the values are the same");
}
else if (60 == 34)
{
    Console.WriteLine();
}
else
{
    Console.WriteLine("the second value is lesser not greater");
}
//? ternary operator
//??
//1-male,2-female,3-unknown
int Gender = 1;  //condition    //true           //false            
var result = (Gender == 1) ? 3 : Gender;

Console.WriteLine(result);


//switch case

int month = 3;

switch(month)
{ 
    case 1:
        Console.WriteLine("January");
        break;
    case 2:
        Console.WriteLine("February");
        break;
    case 3:
        Console.WriteLine("March");
        break;
    case 4:
        Console.WriteLine("April");
        break;
    case 5:
        Console.WriteLine("May");
        break;
    case 6:
        Console.WriteLine("June");
        break;
    default:
        Console.WriteLine("value does not exist");
        break;

}
