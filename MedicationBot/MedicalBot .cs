using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MedicationBot
{
    internal class MedicalBot
    {
        const string BotName = "Bob";

        public static string GetBotName()
        {
            return "Bob";
        }

        public void PrescribeMedication(Patient patient)
        {
            string symptoms = patient.GetSymptoms();
            string medicine = "";

            if (symptoms.Equals("Headache", StringComparison.OrdinalIgnoreCase))
            {
                medicine = "ibuprofen";
            }
            else if (symptoms.Equals("Skin rashes", StringComparison.OrdinalIgnoreCase))
            {
                medicine = "diphenhydramine";
            }
            else if (symptoms.Equals("Dizziness", StringComparison.OrdinalIgnoreCase))
            {
                string medicalHistory = patient.GetMedicalHistory();
                if (!string.IsNullOrEmpty(medicalHistory) && 
                    medicalHistory.Contains("diabetes", StringComparison.OrdinalIgnoreCase))
                {
                    medicine = "metformin";
                }
                else
                {
                    medicine = "dimenhydrinate";
                }
            }

            string dosage = GetDosage(medicine);
            string prescription = $"{medicine} - {dosage}";
            patient.SetPrescription(prescription);

            string GetDosage(string medicineName)
            {
                int patientAge = patient.GetAge();

                return medicineName.ToLower() switch
                {
                    "ibuprofen" => patientAge < 18 ? "400 mg" : "800 mg",
                    "diphenhydramine" => patientAge < 18 ? "50 mg" : "300 mg",
                    "dimenhydrinate" => patientAge < 18 ? "50 mg" : "400 mg",
                    "metformin" => "500 mg",
                    _ => "Unknown dosage"
                };
            }
        }
    }
}
