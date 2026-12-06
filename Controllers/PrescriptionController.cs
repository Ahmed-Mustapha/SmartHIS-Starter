using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHIS.Data;
using SmartHIS.Models;

namespace SmartHIS.Controllers;

public class PrescriptionController : Controller
{
    private readonly ApplicationDbContext _db;

    public PrescriptionController(ApplicationDbContext db)
    {
        _db = db;
    }

    // GET /Prescription?patientId=1&search=para&medicationId=3
    public async Task<IActionResult> Index(int? patientId, string? search, int? medicationId)
    {
        var model = new PrescriptionViewModel { Search = search };

        // ------------------------------------------------------------------
        // TODO 1 – Patient selection
        //   Load the list of patients for a dropdown, and the selected patient
        //   when patientId has a value.
        // ------------------------------------------------------------------

        // ------------------------------------------------------------------
        // TODO 2 – Medication search
        //   When search has a value, find medications whose name contains it
        //   (case-insensitive). Hint: EF.Functions.ILike(...)
        // ------------------------------------------------------------------

        // ------------------------------------------------------------------
        // TODO 3 – Medication selection
        //   Load the selected medication when medicationId has a value.
        // ------------------------------------------------------------------

        // ------------------------------------------------------------------
        // TODO 4 – Pregnancy safety check (25 marks)
        //   1. Is the patient female?
        //   2. Is the pregnancy status Pregnant?
        //   3. Does the medication have a recorded pregnancy warning?
        //   4. What is the warning status?
        //
        //   Warning              -> prominent safety alert
        //   Caution              -> precaution message
        //   No warning recorded  -> explain that no warning is recorded
        //   Unknown              -> request clinical verification
        //
        //   Missing information must NEVER be treated as proof of safety.
        //   Think about: a female patient whose pregnancy status is Unknown.
        // ------------------------------------------------------------------

        await Task.CompletedTask; // remove once you add real async calls
        return View(model);
    }

    // ----------------------------------------------------------------------
    // TODO 5 – Save the prescription
    //   Create a Prescription (patient, doctor name) and a PrescriptionItem
    //   (medication, dosage, instructions), save both, then show a
    //   confirmation to the doctor.
    // ----------------------------------------------------------------------
    // [HttpPost]
    // [ValidateAntiForgeryToken]
    // public async Task<IActionResult> Save(...)
    // {
    // }
}
