namespace PolyclinicManager.Models;

public class Patient
{
    public int PatientID { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public DateTime BirthDate { get; set; } = DateTime.Today;

    public string PassportData { get; set; } = string.Empty;

    public string HomeAddress { get; set; } = string.Empty;
}
