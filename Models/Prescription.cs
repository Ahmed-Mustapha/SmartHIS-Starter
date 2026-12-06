using System.ComponentModel.DataAnnotations.Schema;

namespace SmartHIS.Models;

[Table("prescriptions")]
public class Prescription
{
    [Column("prescription_id")]
    public int PrescriptionId { get; set; }

    [Column("patient_id")]
    public int PatientId { get; set; }

    // Leave unset to let PostgreSQL fill CURRENT_TIMESTAMP.
    // If you set it yourself, use DateTime.Now (not DateTime.UtcNow) because the column has no time zone.
    [Column("prescription_date")]
    public DateTime PrescriptionDate { get; set; }

    [Column("doctor_name")]
    public string? DoctorName { get; set; }

    public Patient? Patient { get; set; }
    public List<PrescriptionItem> Items { get; set; } = new();
}

[Table("prescription_items")]
public class PrescriptionItem
{
    [Column("item_id")]
    public int ItemId { get; set; }

    [Column("prescription_id")]
    public int PrescriptionId { get; set; }

    [Column("medication_id")]
    public int MedicationId { get; set; }

    [Column("dosage")]
    public string? Dosage { get; set; }

    [Column("instructions")]
    public string? Instructions { get; set; }

    public Prescription? Prescription { get; set; }
    public Medication? Medication { get; set; }
}
