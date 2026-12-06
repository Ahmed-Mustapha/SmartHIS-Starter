namespace SmartHIS.Models;

/// <summary>
/// Data passed to Views/Prescription/Index.cshtml.
/// Participants may change this freely.
/// </summary>
public class PrescriptionViewModel
{
    public List<Patient> Patients { get; set; } = new();
    public Patient? SelectedPatient { get; set; }

    public string? Search { get; set; }
    public List<Medication> SearchResults { get; set; } = new();
    public Medication? SelectedMedication { get; set; }

    // TODO (participants): decide how to represent the safety alert,
    // e.g. an alert level (danger / warning / info) plus a message.
    public string? AlertLevel { get; set; }
    public string? AlertMessage { get; set; }

    public string? StatusMessage { get; set; }
}
