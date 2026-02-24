using System;

namespace lisson_13;

public abstract class Animal
{
    protected string Name;

    public void SetName(string name)
    {
        Name = name;
    }

    public string GetName()
    {
        return Name;
    }

    public abstract void Eat();
}
