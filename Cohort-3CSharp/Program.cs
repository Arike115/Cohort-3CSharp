//See https://aka.ms/new-console-template for more information
using Cohort_3CSharp;

Console.WriteLine("hello world");


var equal = Calculator<string>.AreEqual("67","567.97");
var result = Calculator<int>.AreEqual(67, 56);

if (equal)
{
    Console.WriteLine("the values are equal");
}
else
{
    Console.WriteLine("the values are not equal");
}
