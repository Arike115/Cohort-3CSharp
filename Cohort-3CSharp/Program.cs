//See https://aka.ms/new-console-template for more information

//icollection
//ilist
//list

using Cohort_3CSharp;
using System.Collections;
using System.Collections.Generic;

//Queue
//FIFO style(first in first out)
Queue<int> DataId = new Queue<int>();
DataId.Enqueue(102);
DataId.Enqueue(103);
DataId.Enqueue(104);
DataId.Enqueue(105);
DataId.Enqueue(106);
DataId.Enqueue(107);
DataId.Enqueue(108);
DataId.Enqueue(109);

//foreach (var item in DataId)
//{
//    Console.WriteLine(item);
//}

//Console.WriteLine("Total Data  :{0}", DataId.Count());

////while(DataId.Count() > 0)
////    Console.WriteLine(DataId.Dequeue());

//if(DataId.Count() > 0 )
//{
//    Console.WriteLine(DataId.Dequeue());
//}

//Console.WriteLine("Total Data  :{0}", DataId.Count());


Stack<string> values = new Stack<string>();
values.Push("Corrolla");
values.Push("Mercedes");
values.Push("Audi");
values.Push("VolksWagan");
values.Push("Toyota");
values.Push("Camry");

////foreach(var item in values)
////    Console.WriteLine(item);
//Console.WriteLine("Total Data  :{0}", values.Count());

//if (DataId.Count() > 0)
//{
//    Console.WriteLine(values.Peek());
//}

//Console.WriteLine("Total Data  :{0}", values.Count());



DictionaryClass.MyMethod();