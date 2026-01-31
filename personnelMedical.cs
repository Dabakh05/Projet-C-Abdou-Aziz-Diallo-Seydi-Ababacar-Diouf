public class PersonnelMedical : Personne
{
    public string Matricule { get; private set; }

    public PersonnelMedical(string nom, int age, string matricule) : base(nom, age)
    {
        Matricule = matricule;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine($"Personnel Médical: {Nom}, Âge: {Age}, Matricule: {Matricule}");
    }
}
