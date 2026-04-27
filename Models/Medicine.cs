namespace PolyclinicManager.Models;

public class Medicine
{
    public int MedicineID { get; set; }

    public string MedicineName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string SideEffects { get; set; } = string.Empty;
}
