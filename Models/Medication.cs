using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHIS.Models;

[Table("medications")]
public class Medication
{
    [Column("medication_id")]
    public int MedicationId { get; set; }

    [Column("medication_name")]
    public string MedicationName { get; set; } = "";

    [Column("category")]
    public string? Category { get; set; }

    /// <summary>One of the values in <see cref="MedicationPregnancyStatus"/>.</summary>
    [Column("pregnancy_status")]
    public string PregnancyStatus { get; set; } = MedicationPregnancyStatus.Unknown;

    [Column("safety_message")]
    public string? SafetyMessage { get; set; }

    [Column("information_source")]
    public string? InformationSource { get; set; }
}

/// <summary>Controlled values for medications.pregnancy_status (enforced by a CHECK constraint).</summary>
public static class MedicationPregnancyStatus
{
    public const string Warning = "Warning";
    public const string Caution = "Caution";
    public const string NoWarningRecorded = "No warning recorded";
    public const string Unknown = "Unknown";
}
