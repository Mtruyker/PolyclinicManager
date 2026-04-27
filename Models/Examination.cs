namespace PolyclinicManager.Models;

public class Examination
{
    public int ExaminationID { get; set; }

    public int PatientID { get; set; }

    public int DoctorID { get; set; }

    public DateTime ExaminationDate { get; set; } = DateTime.Now;

    public string ExaminationPlace { get; set; } = string.Empty;

    public string Symptoms { get; set; } = string.Empty;

    public string Diagnosis { get; set; } = string.Empty;

    public string Prescriptions { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public string DoctorName { get; set; } = string.Empty;

    public string DisplayLabel => $"{PatientName} | {ExaminationDate:dd.MM.yyyy HH:mm} | {DoctorName}";
}
