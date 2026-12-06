using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHIS.Models;

[Table("patients")]
public class Patient
{
    [Column("patient_id")]
    public int PatientId { get; set; }

    [Column("hospital_number")]
    public string HospitalNumber { get; set; } = "";

    [Column("full_name")]
    public string FullName { get; set; } = "";

    [Column("gender")]
    public string Gender { get; set; } = "";

    /// <summary>One of the values in <see cref="PatientPregnancyStatus"/>.</summary>
    [Column("pregnancy_status")]
    public string PregnancyStatus { get; set; } = PatientPregnancyStatus.Unknown;

    public List<Prescription> Prescriptions { get; set; } = new();
}

/// <summary>Controlled values for patients.pregnancy_status (enforced by a CHECK constraint).</summary>
public static class PatientPregnancyStatus
{
    public const string Pregnant = "Pregnant";
    public const string NotPregnant = "Not Pregnant";
    public const string Unknown = "Unknown";
    public const string NotApplicable = "Not Applicable";
}
