


using lisson_13;
// using System.Collections.Generic;
// List<Person> people = new List<Person>
// {
//     new Teacher("ali"),
//     new Student("tectov"),
//     new Student("orzu")
// };
// foreach (Person person in people) 
// {
//     Console.WriteLine(person);
// }




string dogName = Console.ReadLine();
Dog dog = new Dog();
dog.SetName(dogName);
Console.WriteLine(dog.GetName());
dog.Eat();