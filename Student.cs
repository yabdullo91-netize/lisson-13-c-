using System;
using System.Security.Cryptography.X509Certificates;

namespace lisson_13;

public class Student:Person
{
    public Student(string name) : base(name) { }

   public override string ToString()
    {
        return $"The {Name} is studying";
    }
}
