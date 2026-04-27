using Microsoft.Data.SqlClient;
using PolyclinicManager.Models;

namespace PolyclinicManager.Services;

public class SqlServerService
{
    private readonly string _connectionString;

    public SqlServerService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Patient>> GetPatientsAsync()
    {
        const string sql = """
            SELECT PatientID, FullName, Gender, BirthDate, PassportData, HomeAddress
            FROM Patients
            ORDER BY FullName;
            """;

        var result = new List<Patient>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new Patient
            {
                PatientID = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Gender = reader.GetString(2),
                BirthDate = reader.GetDateTime(3),
                PassportData = reader.GetString(4),
                HomeAddress = reader.GetString(5)
            });
        }

        return result;
    }

    public async Task SavePatientAsync(Patient patient)
    {
        var sql = patient.PatientID == 0
            ? """
              INSERT INTO Patients (FullName, Gender, BirthDate, PassportData, HomeAddress)
              VALUES (@FullName, @Gender, @BirthDate, @PassportData, @HomeAddress);
              """
            : """
              UPDATE Patients
              SET FullName = @FullName,
                  Gender = @Gender,
                  BirthDate = @BirthDate,
                  PassportData = @PassportData,
                  HomeAddress = @HomeAddress
              WHERE PatientID = @PatientID;
              """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PatientID", patient.PatientID);
        command.Parameters.AddWithValue("@FullName", patient.FullName);
        command.Parameters.AddWithValue("@Gender", patient.Gender);
        command.Parameters.AddWithValue("@BirthDate", patient.BirthDate);
        command.Parameters.AddWithValue("@PassportData", patient.PassportData);
        command.Parameters.AddWithValue("@HomeAddress", patient.HomeAddress);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeletePatientAsync(int patientId)
    {
        const string sql = "DELETE FROM Patients WHERE PatientID = @PatientID;";
        await ExecuteDeleteAsync(sql, "@PatientID", patientId);
    }

    public async Task<List<Doctor>> GetDoctorsAsync()
    {
        const string sql = """
            SELECT DoctorID, FullName, Specialization, Phone
            FROM Doctors
            ORDER BY FullName;
            """;

        var result = new List<Doctor>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new Doctor
            {
                DoctorID = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Specialization = reader.GetString(2),
                Phone = reader.GetString(3)
            });
        }

        return result;
    }

    public async Task SaveDoctorAsync(Doctor doctor)
    {
        var sql = doctor.DoctorID == 0
            ? """
              INSERT INTO Doctors (FullName, Specialization, Phone)
              VALUES (@FullName, @Specialization, @Phone);
              """
            : """
              UPDATE Doctors
              SET FullName = @FullName,
                  Specialization = @Specialization,
                  Phone = @Phone
              WHERE DoctorID = @DoctorID;
              """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@DoctorID", doctor.DoctorID);
        command.Parameters.AddWithValue("@FullName", doctor.FullName);
        command.Parameters.AddWithValue("@Specialization", doctor.Specialization);
        command.Parameters.AddWithValue("@Phone", doctor.Phone);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteDoctorAsync(int doctorId)
    {
        const string sql = "DELETE FROM Doctors WHERE DoctorID = @DoctorID;";
        await ExecuteDeleteAsync(sql, "@DoctorID", doctorId);
    }

    public async Task<List<Medicine>> GetMedicinesAsync()
    {
        const string sql = """
            SELECT MedicineID, MedicineName, Description, SideEffects
            FROM Medicines
            ORDER BY MedicineName;
            """;

        var result = new List<Medicine>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new Medicine
            {
                MedicineID = reader.GetInt32(0),
                MedicineName = reader.GetString(1),
                Description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                SideEffects = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
            });
        }

        return result;
    }

    public async Task SaveMedicineAsync(Medicine medicine)
    {
        var sql = medicine.MedicineID == 0
            ? """
              INSERT INTO Medicines (MedicineName, Description, SideEffects)
              VALUES (@MedicineName, @Description, @SideEffects);
              """
            : """
              UPDATE Medicines
              SET MedicineName = @MedicineName,
                  Description = @Description,
                  SideEffects = @SideEffects
              WHERE MedicineID = @MedicineID;
              """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@MedicineID", medicine.MedicineID);
        command.Parameters.AddWithValue("@MedicineName", medicine.MedicineName);
        command.Parameters.AddWithValue("@Description", medicine.Description);
        command.Parameters.AddWithValue("@SideEffects", medicine.SideEffects);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteMedicineAsync(int medicineId)
    {
        const string sql = "DELETE FROM Medicines WHERE MedicineID = @MedicineID;";
        await ExecuteDeleteAsync(sql, "@MedicineID", medicineId);
    }

    public async Task<List<Examination>> GetExaminationsAsync()
    {
        const string sql = """
            SELECT
                e.ExaminationID,
                e.PatientID,
                e.DoctorID,
                e.ExaminationDate,
                e.ExaminationPlace,
                e.Symptoms,
                e.Diagnosis,
                e.Prescriptions,
                p.FullName AS PatientName,
                d.FullName AS DoctorName
            FROM Examinations e
            JOIN Patients p ON e.PatientID = p.PatientID
            JOIN Doctors d ON e.DoctorID = d.DoctorID
            ORDER BY e.ExaminationDate DESC;
            """;

        var result = new List<Examination>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new Examination
            {
                ExaminationID = reader.GetInt32(0),
                PatientID = reader.GetInt32(1),
                DoctorID = reader.GetInt32(2),
                ExaminationDate = reader.GetDateTime(3),
                ExaminationPlace = reader.GetString(4),
                Symptoms = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                Diagnosis = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                Prescriptions = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                PatientName = reader.GetString(8),
                DoctorName = reader.GetString(9)
            });
        }

        return result;
    }

    public async Task SaveExaminationAsync(Examination examination)
    {
        var sql = examination.ExaminationID == 0
            ? """
              INSERT INTO Examinations
                  (PatientID, DoctorID, ExaminationDate, ExaminationPlace, Symptoms, Diagnosis, Prescriptions)
              VALUES
                  (@PatientID, @DoctorID, @ExaminationDate, @ExaminationPlace, @Symptoms, @Diagnosis, @Prescriptions);
              """
            : """
              UPDATE Examinations
              SET PatientID = @PatientID,
                  DoctorID = @DoctorID,
                  ExaminationDate = @ExaminationDate,
                  ExaminationPlace = @ExaminationPlace,
                  Symptoms = @Symptoms,
                  Diagnosis = @Diagnosis,
                  Prescriptions = @Prescriptions
              WHERE ExaminationID = @ExaminationID;
              """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@ExaminationID", examination.ExaminationID);
        command.Parameters.AddWithValue("@PatientID", examination.PatientID);
        command.Parameters.AddWithValue("@DoctorID", examination.DoctorID);
        command.Parameters.AddWithValue("@ExaminationDate", examination.ExaminationDate);
        command.Parameters.AddWithValue("@ExaminationPlace", examination.ExaminationPlace);
        command.Parameters.AddWithValue("@Symptoms", examination.Symptoms);
        command.Parameters.AddWithValue("@Diagnosis", examination.Diagnosis);
        command.Parameters.AddWithValue("@Prescriptions", examination.Prescriptions);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeleteExaminationAsync(int examinationId)
    {
        const string sql = "DELETE FROM Examinations WHERE ExaminationID = @ExaminationID;";
        await ExecuteDeleteAsync(sql, "@ExaminationID", examinationId);
    }

    public async Task<List<PrescribedMedicine>> GetPrescribedMedicinesAsync()
    {
        const string sql = """
            SELECT
                pm.PrescribedMedicineID,
                pm.ExaminationID,
                pm.MedicineID,
                pm.UsageMethod,
                pm.Dosage,
                CONCAT(p.FullName, N' | ', CONVERT(nvarchar(16), e.ExaminationDate, 120)) AS ExaminationDisplay,
                m.MedicineName
            FROM PrescribedMedicines pm
            JOIN Examinations e ON pm.ExaminationID = e.ExaminationID
            JOIN Patients p ON e.PatientID = p.PatientID
            JOIN Medicines m ON pm.MedicineID = m.MedicineID
            ORDER BY pm.PrescribedMedicineID DESC;
            """;

        var result = new List<PrescribedMedicine>();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new PrescribedMedicine
            {
                PrescribedMedicineID = reader.GetInt32(0),
                ExaminationID = reader.GetInt32(1),
                MedicineID = reader.GetInt32(2),
                UsageMethod = reader.GetString(3),
                Dosage = reader.GetString(4),
                ExaminationDisplay = reader.GetString(5),
                MedicineName = reader.GetString(6)
            });
        }

        return result;
    }

    public async Task SavePrescribedMedicineAsync(PrescribedMedicine prescribedMedicine)
    {
        var sql = prescribedMedicine.PrescribedMedicineID == 0
            ? """
              INSERT INTO PrescribedMedicines (ExaminationID, MedicineID, UsageMethod, Dosage)
              VALUES (@ExaminationID, @MedicineID, @UsageMethod, @Dosage);
              """
            : """
              UPDATE PrescribedMedicines
              SET ExaminationID = @ExaminationID,
                  MedicineID = @MedicineID,
                  UsageMethod = @UsageMethod,
                  Dosage = @Dosage
              WHERE PrescribedMedicineID = @PrescribedMedicineID;
              """;

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@PrescribedMedicineID", prescribedMedicine.PrescribedMedicineID);
        command.Parameters.AddWithValue("@ExaminationID", prescribedMedicine.ExaminationID);
        command.Parameters.AddWithValue("@MedicineID", prescribedMedicine.MedicineID);
        command.Parameters.AddWithValue("@UsageMethod", prescribedMedicine.UsageMethod);
        command.Parameters.AddWithValue("@Dosage", prescribedMedicine.Dosage);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task DeletePrescribedMedicineAsync(int prescribedMedicineId)
    {
        const string sql = "DELETE FROM PrescribedMedicines WHERE PrescribedMedicineID = @PrescribedMedicineID;";
        await ExecuteDeleteAsync(sql, "@PrescribedMedicineID", prescribedMedicineId);
    }

    private async Task ExecuteDeleteAsync(string sql, string parameterName, int id)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue(parameterName, id);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}
