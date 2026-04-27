namespace PolyclinicManager.Models;

public class Doctor
{
    public int DoctorID { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;
}
