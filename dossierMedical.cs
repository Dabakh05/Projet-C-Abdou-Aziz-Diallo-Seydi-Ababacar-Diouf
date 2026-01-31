public class DossierMedical
{
    private string Diagnostic { get; set; }
    private string Traitement { get; set; }

    public DossierMedical(string diagnostic, string traitement)
    {
        Diagnostic = diagnostic;
        Traitement = traitement;
    }

    public void AfficherDossier()
    {
        Console.WriteLine($"Diagnostic: {Diagnostic}, Traitement: {Traitement}");
    }
}
