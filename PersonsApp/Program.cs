using System;
using PersonsApp;

var db = new DbContext();
var persons = db.GetAllPersons();
if (persons != null)
{
    foreach (var person in persons)
    {
        Console.WriteLine(person);
    }
}
else
{
    Console.Write("No data");
}

db.AddPerson(new Person()
{
    LastName = "Smith",
    FirstName = "John",
    BirthDate = new DateOnly(1200, 5, 3)
});
persons = db.GetAllPersons();
if (persons != null)
{
    foreach (var person in persons)
    {
        Console.WriteLine(person);
    }
}
else
{
    Console.Write("No data");
}