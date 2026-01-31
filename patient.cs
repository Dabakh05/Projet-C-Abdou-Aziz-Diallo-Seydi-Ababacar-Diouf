public class Patient : Personne
{
    public string NumeroDossierMedical { get; private set; }

    public Patient(string nom, int age, string numeroDossier) : base(nom, age)
    {
        NumeroDossierMedical = numeroDossier;
    }

    public override void AfficherInfos()
    {
        Console.WriteLine($"Patient: {Nom}, Âge: {Age}, Numéro de Dossier: {NumeroDossierMedical}");
    }
}
