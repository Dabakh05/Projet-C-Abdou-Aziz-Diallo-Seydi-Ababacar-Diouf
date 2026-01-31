public class Medecin : PersonnelMedical
{
    public string Specialite { get; private set; }

    public Medecin(string nom, int age, string matricule, string specialite) : base(nom, age, matricule)
    {
        Specialite = specialite;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine($"Médecin: {Nom}, Âge: {Age}, Matricule: {Matricule}, Spécialité: {Specialite}");
    }
}
