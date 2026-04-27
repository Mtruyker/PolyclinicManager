namespace PolyclinicManager.Models;

public class PrescribedMedicine
{
    public int PrescribedMedicineID { get; set; }

    public int ExaminationID { get; set; }

    public int MedicineID { get; set; }

    public string UsageMethod { get; set; } = string.Empty;

    public string Dosage { get; set; } = string.Empty;

    public string ExaminationDisplay { get; set; } = string.Empty;

    public string MedicineName { get; set; } = string.Empty;
}
