
using DemoDesignPattern.Creational.Builder;

Console.WriteLine("Demo Design Pattern");

Person person = new Person.Builder()
    .LastNameValue("Dupont")
    .AgeValue(42)
    .FirstNameValue("Marie")
    .Build();

Console.WriteLine(person);

var person2 = new Person.Builder()
    .AgeValue (43)
    .Build ();
Console.WriteLine(person2);

var person3 = new Person.Builder()
    .FirstNameValue("toto")
    .LastNameValue("tata")
    .Build();
Console.WriteLine(person3);
