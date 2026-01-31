using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Personne> personnes = new List<Personne>();
        List<Consultation> consultations = new List<Consultation>();

        while (true)
        {
            Console.WriteLine("Menu :");
            Console.WriteLine("1. Ajouter un patient");
            Console.WriteLine("2. Ajouter un médecin");
            Console.WriteLine("3. Ajouter un infirmier");
            Console.WriteLine("4. Créer un dossier médical");
            Console.WriteLine("5. Créer une consultation");
            Console.WriteLine("6. Afficher la liste des personnes");
            Console.WriteLine("7. Afficher les consultations");
            Console.WriteLine("8. Quitter");
            Console.Write("Choisissez une option : ");
            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    Console.Write("Nom du patient : ");
                    string nomPatient = Console.ReadLine();
                    Console.Write("Âge : ");
                    int agePatient = int.Parse(Console.ReadLine());
                    Console.Write("Numéro de dossier médical : ");
                    string numeroDossier = Console.ReadLine();
                    personnes.Add(new Patient(nomPatient, agePatient, numeroDossier));
                    break;

                case "2":
                    Console.Write("Nom du médecin : ");
                    string nomMedecin = Console.ReadLine();
                    Console.Write("Âge : ");
                    int ageMedecin = int.Parse(Console.ReadLine());
                    Console.Write("Matricule : ");
                    string matriculeMedecin = Console.ReadLine();
                    Console.Write("Spécialité : ");
                    string specialite = Console.ReadLine();
                    personnes.Add(new Medecin(nomMedecin, ageMedecin, matriculeMedecin, specialite));
                    break;

                case "3":
                    Console.Write("Nom de l'infirmier : ");
                    string nomInfirmier = Console.ReadLine();
                    Console.Write("Âge : ");
                    int ageInfirmier = int.Parse(Console.ReadLine());
                    Console.Write("Matricule : ");
                    string matriculeInfirmier = Console.ReadLine();
                    Console.Write("Service : ");
                    string service = Console.ReadLine();
                    personnes.Add(new Infirmier(nomInfirmier, ageInfirmier, matriculeInfirmier, service));
                    break;

                case "4":
                    Console.Write("Diagnostic : ");
                    string diagnostic = Console.ReadLine();
                    Console.Write("Traitement : ");
                    string traitement = Console.ReadLine();
                    DossierMedical dossier = new DossierMedical(diagnostic, traitement);
                    break;

                case "5":
                    if (personnes.Count < 2)
                    {
                        Console.WriteLine("Il faut au moins un patient et un médecin pour créer une consultation.");
                        break;
                    }
                    Console.Write("Choisissez un patient par son numéro de dossier : ");
                    string dossierChoisi = Console.ReadLine();
                    Patient patientChoisi = (Patient)personnes.Find(p => p is Patient && ((Patient)p).NumeroDossierMedical == dossierChoisi);
                    Console.Write("Choisissez un médecin par son matricule : ");
                    string matriculeChoisi = Console.ReadLine();
                    Medecin medecinChoisi = (Medecin)personnes.Find(m => m is Medecin && ((Medecin)m).Matricule == matriculeChoisi);
                    Console.Write("Date de consultation (jj/mm/aaaa) : ");
                    DateTime dateConsultation = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
                    consultations.Add(new Consultation(patientChoisi, medecinChoisi, dossier, dateConsultation));
                    break;

                case "6":
                    foreach (var personne in personnes)
                    {
                        personne.AfficherInfos();
                    }
                    break;

                case "7":
                    foreach (var consultation in consultations)
                    {
                        consultation.AfficherInfos();
                    }
                    break;

                case "8":
                    return;

                default:
                    Console.WriteLine("Choix invalide, veuillez réessayer.");
                    break;
            }
        }
    }
}
