using System;

public abstract class Personne
{
    public string Nom { get; private set; }
    public int Age { get; private set; }

    protected Personne(string nom, int age)
    {
        Nom = nom;
        Age = age;
    }

    public abstract void AfficherInfos();
}
