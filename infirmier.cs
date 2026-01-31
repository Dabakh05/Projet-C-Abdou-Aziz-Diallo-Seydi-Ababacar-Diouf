public class Infirmier : PersonnelMedical
{
    public string Service { get; private set; }

    public Infirmier(string nom, int age, string matricule, string service) : base(nom, age, matricule)
    {
        Service = service;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine($"Infirmier: {Nom}, Âge: {Age}, Matricule: {Matricule}, Service: {Service}");
    }
}
