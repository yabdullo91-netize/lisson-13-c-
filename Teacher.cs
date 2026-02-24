using System;

namespace lisson_13;

public class Teacher:Person
{
    public Teacher(string name) : base(name) { }

    public override string ToString()
    {
        return $"The {Name} is explaining";
    }
}
