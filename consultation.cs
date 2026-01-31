using System;

public class Consultation
{
    public Patient Patient { get; private set; }
    public Medecin Medecin { get; private set; }
    public DossierMedical DossierMedical { get; private set; }
    public DateTime DateConsultation { get; private set; }

    public Consultation(Patient patient, Medecin medecin, DossierMedical dossierMedical, DateTime date)
    {
        Patient = patient;
        Medecin = medecin;
        DossierMedical = dossierMedical;
        DateConsultation = date;
    }

    public void AfficherInfos()
    {
        Console.WriteLine($"Consultation le {DateConsultation.ToShortDateString()} :");
        Patient.AfficherInfos();
        Medecin.AfficherInfos();
        DossierMedical.AfficherDossier();
    }
}
