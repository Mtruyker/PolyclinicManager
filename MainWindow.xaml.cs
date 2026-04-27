using Microsoft.Data.SqlClient;
using PolyclinicManager.Models;
using PolyclinicManager.Services;
using System.Windows;
using System.Windows.Controls;

namespace PolyclinicManager;

public partial class MainWindow : Window
{
    private readonly SqlServerService _databaseService = new(DatabaseConfig.ConnectionString);

    private Patient? _selectedPatient;
    private Doctor? _selectedDoctor;
    private Examination? _selectedExamination;
    private Medicine? _selectedMedicine;
    private PrescribedMedicine? _selectedPrescribedMedicine;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        PatientBirthDatePicker.SelectedDate = DateTime.Today;
        ExaminationDatePicker.SelectedDate = DateTime.Today;
        await ExecuteSafeAsync(LoadAllDataAsync, "Данные успешно загружены.");
    }

    private async Task LoadAllDataAsync()
    {
        await LoadPatientsAsync();
        await LoadDoctorsAsync();
        await LoadMedicinesAsync();
        await LoadExaminationsAsync();
        await LoadPrescribedMedicinesAsync();
    }

    private async Task LoadPatientsAsync()
    {
        var patients = await _databaseService.GetPatientsAsync();
        PatientsGrid.ItemsSource = patients;
        ExaminationPatientComboBox.ItemsSource = patients;
    }

    private async Task LoadDoctorsAsync()
    {
        var doctors = await _databaseService.GetDoctorsAsync();
        DoctorsGrid.ItemsSource = doctors;
        ExaminationDoctorComboBox.ItemsSource = doctors;
    }

    private async Task LoadMedicinesAsync()
    {
        var medicines = await _databaseService.GetMedicinesAsync();
        MedicinesGrid.ItemsSource = medicines;
        PrescribedMedicineComboBox.ItemsSource = medicines;
    }

    private async Task LoadExaminationsAsync()
    {
        var examinations = await _databaseService.GetExaminationsAsync();
        ExaminationsGrid.ItemsSource = examinations;
        PrescribedExaminationComboBox.ItemsSource = examinations;
    }

    private async Task LoadPrescribedMedicinesAsync()
    {
        PrescribedMedicinesGrid.ItemsSource = await _databaseService.GetPrescribedMedicinesAsync();
    }

    private async Task ExecuteSafeAsync(Func<Task> action, string successMessage)
    {
        try
        {
            await action();
            SetStatus(successMessage);
        }
        catch (SqlException ex)
        {
            ShowError($"Ошибка SQL Server:\n{ex.Message}");
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void SetStatus(string message)
    {
        StatusTextBlock.Text = message;
    }

    private void ShowError(string message)
    {
        StatusTextBlock.Text = "Ошибка выполнения операции.";
        MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private static string GetComboBoxText(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem comboBoxItem
            ? comboBoxItem.Content?.ToString() ?? string.Empty
            : comboBox.Text;
    }

    private static bool HasText(string? text) => !string.IsNullOrWhiteSpace(text);

    private Patient BuildPatientFromForm()
    {
        return new Patient
        {
            PatientID = _selectedPatient?.PatientID ?? 0,
            FullName = PatientFullNameTextBox.Text.Trim(),
            Gender = GetComboBoxText(PatientGenderComboBox),
            BirthDate = PatientBirthDatePicker.SelectedDate ?? DateTime.Today,
            PassportData = PatientPassportTextBox.Text.Trim(),
            HomeAddress = PatientAddressTextBox.Text.Trim()
        };
    }

    private Doctor BuildDoctorFromForm()
    {
        return new Doctor
        {
            DoctorID = _selectedDoctor?.DoctorID ?? 0,
            FullName = DoctorFullNameTextBox.Text.Trim(),
            Specialization = DoctorSpecializationTextBox.Text.Trim(),
            Phone = DoctorPhoneTextBox.Text.Trim()
        };
    }

    private Examination BuildExaminationFromForm()
    {
        return new Examination
        {
            ExaminationID = _selectedExamination?.ExaminationID ?? 0,
            PatientID = (int?)ExaminationPatientComboBox.SelectedValue ?? 0,
            DoctorID = (int?)ExaminationDoctorComboBox.SelectedValue ?? 0,
            ExaminationDate = ExaminationDatePicker.SelectedDate ?? DateTime.Today,
            ExaminationPlace = ExaminationPlaceTextBox.Text.Trim(),
            Symptoms = SymptomsTextBox.Text.Trim(),
            Diagnosis = DiagnosisTextBox.Text.Trim(),
            Prescriptions = PrescriptionsTextBox.Text.Trim()
        };
    }

    private Medicine BuildMedicineFromForm()
    {
        return new Medicine
        {
            MedicineID = _selectedMedicine?.MedicineID ?? 0,
            MedicineName = MedicineNameTextBox.Text.Trim(),
            Description = MedicineDescriptionTextBox.Text.Trim(),
            SideEffects = MedicineSideEffectsTextBox.Text.Trim()
        };
    }

    private PrescribedMedicine BuildPrescribedMedicineFromForm()
    {
        return new PrescribedMedicine
        {
            PrescribedMedicineID = _selectedPrescribedMedicine?.PrescribedMedicineID ?? 0,
            ExaminationID = (int?)PrescribedExaminationComboBox.SelectedValue ?? 0,
            MedicineID = (int?)PrescribedMedicineComboBox.SelectedValue ?? 0,
            UsageMethod = UsageMethodTextBox.Text.Trim(),
            Dosage = DosageTextBox.Text.Trim()
        };
    }

    private bool ValidatePatient()
    {
        return HasText(PatientFullNameTextBox.Text)
            && HasText(GetComboBoxText(PatientGenderComboBox))
            && PatientBirthDatePicker.SelectedDate is not null
            && HasText(PatientPassportTextBox.Text)
            && HasText(PatientAddressTextBox.Text);
    }

    private bool ValidateDoctor()
    {
        return HasText(DoctorFullNameTextBox.Text)
            && HasText(DoctorSpecializationTextBox.Text)
            && HasText(DoctorPhoneTextBox.Text);
    }

    private bool ValidateExamination()
    {
        return (int?)ExaminationPatientComboBox.SelectedValue > 0
            && (int?)ExaminationDoctorComboBox.SelectedValue > 0
            && ExaminationDatePicker.SelectedDate is not null
            && HasText(ExaminationPlaceTextBox.Text);
    }

    private bool ValidateMedicine()
    {
        return HasText(MedicineNameTextBox.Text);
    }

    private bool ValidatePrescribedMedicine()
    {
        return (int?)PrescribedExaminationComboBox.SelectedValue > 0
            && (int?)PrescribedMedicineComboBox.SelectedValue > 0
            && HasText(UsageMethodTextBox.Text)
            && HasText(DosageTextBox.Text);
    }

    private void ClearPatientForm()
    {
        _selectedPatient = null;
        PatientFullNameTextBox.Clear();
        PatientGenderComboBox.SelectedIndex = -1;
        PatientBirthDatePicker.SelectedDate = DateTime.Today;
        PatientPassportTextBox.Clear();
        PatientAddressTextBox.Clear();
        PatientsGrid.SelectedItem = null;
    }

    private void ClearDoctorForm()
    {
        _selectedDoctor = null;
        DoctorFullNameTextBox.Clear();
        DoctorSpecializationTextBox.Clear();
        DoctorPhoneTextBox.Clear();
        DoctorsGrid.SelectedItem = null;
    }

    private void ClearExaminationForm()
    {
        _selectedExamination = null;
        ExaminationPatientComboBox.SelectedIndex = -1;
        ExaminationDoctorComboBox.SelectedIndex = -1;
        ExaminationDatePicker.SelectedDate = DateTime.Today;
        ExaminationPlaceTextBox.Clear();
        SymptomsTextBox.Clear();
        DiagnosisTextBox.Clear();
        PrescriptionsTextBox.Clear();
        ExaminationsGrid.SelectedItem = null;
    }

    private void ClearMedicineForm()
    {
        _selectedMedicine = null;
        MedicineNameTextBox.Clear();
        MedicineDescriptionTextBox.Clear();
        MedicineSideEffectsTextBox.Clear();
        MedicinesGrid.SelectedItem = null;
    }

    private void ClearPrescribedMedicineForm()
    {
        _selectedPrescribedMedicine = null;
        PrescribedExaminationComboBox.SelectedIndex = -1;
        PrescribedMedicineComboBox.SelectedIndex = -1;
        UsageMethodTextBox.Clear();
        DosageTextBox.Clear();
        PrescribedMedicinesGrid.SelectedItem = null;
    }

    private async void RefreshAllButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(LoadAllDataAsync, "Все таблицы обновлены.");
    }

    private async void TestConnectionButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(async () =>
        {
            await using var connection = new SqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();
        }, "Подключение к SQL Server успешно установлено.");
    }

    private void PatientsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PatientsGrid.SelectedItem is not Patient patient)
        {
            return;
        }

        _selectedPatient = patient;
        PatientFullNameTextBox.Text = patient.FullName;
        PatientGenderComboBox.Text = patient.Gender;
        PatientBirthDatePicker.SelectedDate = patient.BirthDate;
        PatientPassportTextBox.Text = patient.PassportData;
        PatientAddressTextBox.Text = patient.HomeAddress;
    }

    private async void SavePatientButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidatePatient())
        {
            ShowError("Заполните все обязательные поля пациента.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.SavePatientAsync(BuildPatientFromForm());
            await LoadPatientsAsync();
            await LoadExaminationsAsync();
            await LoadPrescribedMedicinesAsync();
            ClearPatientForm();
        }, "Данные пациента сохранены.");
    }

    private async void DeletePatientButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPatient is null)
        {
            ShowError("Сначала выберите пациента для удаления.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.DeletePatientAsync(_selectedPatient.PatientID);
            await LoadPatientsAsync();
            await LoadExaminationsAsync();
            await LoadPrescribedMedicinesAsync();
            ClearPatientForm();
        }, "Пациент удален.");
    }

    private async void LoadPatientsButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(LoadPatientsAsync, "Список пациентов обновлен.");
    }

    private void NewPatientButton_Click(object sender, RoutedEventArgs e)
    {
        ClearPatientForm();
        SetStatus("Форма пациента очищена.");
    }

    private void DoctorsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DoctorsGrid.SelectedItem is not Doctor doctor)
        {
            return;
        }

        _selectedDoctor = doctor;
        DoctorFullNameTextBox.Text = doctor.FullName;
        DoctorSpecializationTextBox.Text = doctor.Specialization;
        DoctorPhoneTextBox.Text = doctor.Phone;
    }

    private async void SaveDoctorButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateDoctor())
        {
            ShowError("Заполните все обязательные поля врача.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.SaveDoctorAsync(BuildDoctorFromForm());
            await LoadDoctorsAsync();
            await LoadExaminationsAsync();
            ClearDoctorForm();
        }, "Данные врача сохранены.");
    }

    private async void DeleteDoctorButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedDoctor is null)
        {
            ShowError("Сначала выберите врача для удаления.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.DeleteDoctorAsync(_selectedDoctor.DoctorID);
            await LoadDoctorsAsync();
            await LoadExaminationsAsync();
            ClearDoctorForm();
        }, "Врач удален.");
    }

    private async void LoadDoctorsButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(LoadDoctorsAsync, "Список врачей обновлен.");
    }

    private void NewDoctorButton_Click(object sender, RoutedEventArgs e)
    {
        ClearDoctorForm();
        SetStatus("Форма врача очищена.");
    }

    private void ExaminationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ExaminationsGrid.SelectedItem is not Examination examination)
        {
            return;
        }

        _selectedExamination = examination;
        ExaminationPatientComboBox.SelectedValue = examination.PatientID;
        ExaminationDoctorComboBox.SelectedValue = examination.DoctorID;
        ExaminationDatePicker.SelectedDate = examination.ExaminationDate;
        ExaminationPlaceTextBox.Text = examination.ExaminationPlace;
        SymptomsTextBox.Text = examination.Symptoms;
        DiagnosisTextBox.Text = examination.Diagnosis;
        PrescriptionsTextBox.Text = examination.Prescriptions;
    }

    private async void SaveExaminationButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateExamination())
        {
            ShowError("Заполните обязательные поля осмотра.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.SaveExaminationAsync(BuildExaminationFromForm());
            await LoadExaminationsAsync();
            await LoadPrescribedMedicinesAsync();
            ClearExaminationForm();
        }, "Осмотр сохранен.");
    }

    private async void DeleteExaminationButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedExamination is null)
        {
            ShowError("Сначала выберите осмотр для удаления.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.DeleteExaminationAsync(_selectedExamination.ExaminationID);
            await LoadExaminationsAsync();
            await LoadPrescribedMedicinesAsync();
            ClearExaminationForm();
        }, "Осмотр удален.");
    }

    private async void LoadExaminationsButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(LoadExaminationsAsync, "Список осмотров обновлен.");
    }

    private void NewExaminationButton_Click(object sender, RoutedEventArgs e)
    {
        ClearExaminationForm();
        SetStatus("Форма осмотра очищена.");
    }

    private void MedicinesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MedicinesGrid.SelectedItem is not Medicine medicine)
        {
            return;
        }

        _selectedMedicine = medicine;
        MedicineNameTextBox.Text = medicine.MedicineName;
        MedicineDescriptionTextBox.Text = medicine.Description;
        MedicineSideEffectsTextBox.Text = medicine.SideEffects;
    }

    private async void SaveMedicineButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidateMedicine())
        {
            ShowError("Введите название лекарства.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.SaveMedicineAsync(BuildMedicineFromForm());
            await LoadMedicinesAsync();
            await LoadPrescribedMedicinesAsync();
            ClearMedicineForm();
        }, "Лекарство сохранено.");
    }

    private async void DeleteMedicineButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedMedicine is null)
        {
            ShowError("Сначала выберите лекарство для удаления.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.DeleteMedicineAsync(_selectedMedicine.MedicineID);
            await LoadMedicinesAsync();
            await LoadPrescribedMedicinesAsync();
            ClearMedicineForm();
        }, "Лекарство удалено.");
    }

    private async void LoadMedicinesButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(LoadMedicinesAsync, "Список лекарств обновлен.");
    }

    private void NewMedicineButton_Click(object sender, RoutedEventArgs e)
    {
        ClearMedicineForm();
        SetStatus("Форма лекарства очищена.");
    }

    private void PrescribedMedicinesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PrescribedMedicinesGrid.SelectedItem is not PrescribedMedicine prescribedMedicine)
        {
            return;
        }

        _selectedPrescribedMedicine = prescribedMedicine;
        PrescribedExaminationComboBox.SelectedValue = prescribedMedicine.ExaminationID;
        PrescribedMedicineComboBox.SelectedValue = prescribedMedicine.MedicineID;
        UsageMethodTextBox.Text = prescribedMedicine.UsageMethod;
        DosageTextBox.Text = prescribedMedicine.Dosage;
    }

    private async void SavePrescribedMedicineButton_Click(object sender, RoutedEventArgs e)
    {
        if (!ValidatePrescribedMedicine())
        {
            ShowError("Заполните обязательные поля назначения.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.SavePrescribedMedicineAsync(BuildPrescribedMedicineFromForm());
            await LoadPrescribedMedicinesAsync();
            ClearPrescribedMedicineForm();
        }, "Назначение сохранено.");
    }

    private async void DeletePrescribedMedicineButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPrescribedMedicine is null)
        {
            ShowError("Сначала выберите назначение для удаления.");
            return;
        }

        await ExecuteSafeAsync(async () =>
        {
            await _databaseService.DeletePrescribedMedicineAsync(_selectedPrescribedMedicine.PrescribedMedicineID);
            await LoadPrescribedMedicinesAsync();
            ClearPrescribedMedicineForm();
        }, "Назначение удалено.");
    }

    private async void LoadPrescribedMedicinesButton_Click(object sender, RoutedEventArgs e)
    {
        await ExecuteSafeAsync(LoadPrescribedMedicinesAsync, "Список назначений обновлен.");
    }

    private void NewPrescribedMedicineButton_Click(object sender, RoutedEventArgs e)
    {
        ClearPrescribedMedicineForm();
        SetStatus("Форма назначения очищена.");
    }
}
