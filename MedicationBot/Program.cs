// See https://aka.ms/new-console-template for more information
using MedicationBot;

Console.WriteLine("Hi, I'm Bob. I'm here to help you in your medication.");
Console.WriteLine();

// Create a new patient
Patient patient = new Patient();

// Collect patient details
Console.Write("Enter Patient Name: ");
string name = Console.ReadLine();
if (!patient.SetName(name, out string nameError))
{
    Console.WriteLine($"Error: {nameError}");
    return;
}

Console.Write("Enter Patient Age: ");
agelabel:
if (!int.TryParse(Console.ReadLine(), out int age))
{
    Console.WriteLine($"Please enter a valid age");
    goto agelabel;
}

if (!patient.SetAge(age, out string? ageError))
{
    Console.WriteLine($"Error: {ageError ?? "Invalid age input"}");
    goto agelabel;
}

Console.Write("Enter Patient Gender: ");
string gender = Console.ReadLine();
if (!patient.SetGender(gender, out string genderError))
{
    Console.WriteLine($"Error: {genderError}");
    return;
}

Console.Write("Enter Medical History. Eg: Diabetes. Press Enter for None: ");
string medicalHistory = Console.ReadLine();
if (!string.IsNullOrEmpty(medicalHistory))
{
    patient.SetMedicalHistory(medicalHistory);
}

Console.WriteLine();
Console.WriteLine("Select Symptom Code:");
Console.WriteLine("S1 - Headache");
Console.WriteLine("S2 - Skin rashes");
Console.WriteLine("S3 - Dizziness");
Console.Write("Enter Symptom Code: ");
string symptomCode = Console.ReadLine();
if (!patient.SetSymptomCode(symptomCode, out string symptomError))
{
    Console.WriteLine($"Error: {symptomError}");
    return;
}

// Prescribe medication
MedicalBot bot = new MedicalBot();
bot.PrescribeMedication(patient);

// Display results
Console.WriteLine();
Console.WriteLine("=== Prescription ===");
Console.WriteLine($"Patient Name: {patient.GetName()}");
Console.WriteLine($"Symptoms: {patient.GetSymptoms()}");
Console.WriteLine($"Prescription: {patient.GetPrescription()}");
Console.ReadKey();
