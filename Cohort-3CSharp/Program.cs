using Cohort_3CSharp;

var cust = new List<Customer>
{
    new Customer { Id = 201, Name = "Alice"},
    new Customer { Id = 202, Name = "Grace"},
    new Customer { Id = 203, Name = "Anita"},
    new Customer { Id = 204, Name = "Ben"},
    new Customer { Id = 205, Name = "Tochi"},

};

var order = new List<Order>
{
    new Order { OrderId = 1,CustomerId = 204,ProductName = "Semo"},
    new Order { OrderId = 2, CustomerId = 205,ProductName = "Beans"},
    new Order { OrderId = 3, CustomerId = 203,ProductName = "Wheat"},
    new Order { OrderId = 4, CustomerId = 201,ProductName = "Rice"},
    new Order { OrderId = 5, CustomerId = 204,ProductName = "Spaghetti"},
    new Order { OrderId = 6, CustomerId = 205,ProductName = "Water"},
    new Order { OrderId = 7,ProductName = "Garri"},

};


//inner join(Join)
//Query Syntax

var data = from c in cust
           join o in order
           on c.Id equals o.CustomerId
           select new { c.Name, o.ProductName };
//Method Syntax
var data2 = cust.Join(
    order,
    c => c.Id,
    o => o.CustomerId,
    (c, o) => new
    {
        c.Name,
        o.ProductName
    });


//foreach (var value in data)
//{
//    Console.WriteLine(value);
//}

//left Join

var leftjoindata = from c in cust //left
                   join o in order //right
                   on c.Id equals o.CustomerId
                   into custGroup
                   from o in custGroup.DefaultIfEmpty()
                   select new { c, o };
//foreach(var result in leftjoindata)
//{
//    Console.WriteLine($"CustName:{result.c.Name}, Product: {result.o?.ProductName}");
//}

//GroupJoin
var groupjoindata = cust.GroupJoin(order, c => c.Id, o => o.CustomerId,
                                    (c, o) => new { c, o });

foreach(var result in groupjoindata)
{
    Console.WriteLine(result.c.Name);
    Console.WriteLine("*******************************");
    foreach(var result2 in result.o)
    {
        Console.WriteLine(result2.ProductName);
    }
}
   
