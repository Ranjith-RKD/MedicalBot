namespace MedicationBot
{
    public class Patient
    {
        // Fields
        private string name;
        private int age;
        private string gender;
        private string medicalHistory;
        private string symptomCode;
        private string prescription;

        // Get/Set methods for Name
        public string GetName()
        {
            return name;
        }

        public bool SetName(string name, out string errorMessage)
        {
            if (string.IsNullOrEmpty(name))
            {
                errorMessage = "Patient name should not be null or empty.";
                return false;
            }

            if (name.Length < 2)
            {
                errorMessage = "Patient name should contain at least two or more characters.";
                return false;
            }

            this.name = name;
            errorMessage = string.Empty;
            return true;
        }

        // Get/Set methods for Age
        public int GetAge()
        {
            return age;
        }

        public bool SetAge(int age, out string errorMessage)
        {
            if (age < 0)
            {
                errorMessage = "Patient age can't be negative.";
                return false;
            }

            if (age > 100)
            {
                errorMessage = "Patient age can't be greater than 100.";
                return false;
            }

            this.age = age;
            errorMessage = string.Empty;
            return true;
        }

        // Get/Set methods for Gender
        public string GetGender()
        {
            return gender;
        }

        public bool SetGender(string gender, out string errorMessage)
        {
            if (string.IsNullOrEmpty(gender) || 
                (!gender.Equals("Male", System.StringComparison.OrdinalIgnoreCase) &&
                 !gender.Equals("Female", System.StringComparison.OrdinalIgnoreCase) &&
                 !gender.Equals("Other", System.StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Patient gender should be either Male, Female or Other.";
                return false;
            }

            this.gender = gender;
            errorMessage = string.Empty;
            return true;
        }

        // Get/Set methods for Medical History
        public string GetMedicalHistory()
        {
            return medicalHistory;
        }

        public void SetMedicalHistory(string medicalHistory)
        {
            this.medicalHistory = medicalHistory;
        }

        // Set method for Symptom Code
        public bool SetSymptomCode(string symptomCode, out string errorMessage)
        {
            if (string.IsNullOrEmpty(symptomCode) ||
                (!symptomCode.Equals("S1", System.StringComparison.OrdinalIgnoreCase) &&
                 !symptomCode.Equals("S2", System.StringComparison.OrdinalIgnoreCase) &&
                 !symptomCode.Equals("S3", System.StringComparison.OrdinalIgnoreCase)))
            {
                errorMessage = "Symptom Code should either be S1, S2, or S3.";
                return false;
            }

            this.symptomCode = symptomCode;
            errorMessage = string.Empty;
            return true;
        }

        // Get method for Symptoms
        public string GetSymptoms()
        {
            if (string.IsNullOrEmpty(symptomCode))
            {
                return "Unknown";
            }

            return symptomCode.ToUpper() switch
            {
                "S1" => "Headache",
                "S2" => "Skin rashes",
                "S3" => "Dizziness",
                _ => "Unknown"
            };
        }

        // Get/Set methods for Prescription
        public string GetPrescription()
        {
            return prescription;
        }

        public void SetPrescription(string prescription)
        {
            this.prescription = prescription;
        }
    }
}