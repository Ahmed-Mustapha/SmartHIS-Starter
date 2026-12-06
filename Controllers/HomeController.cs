using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHIS.Data;
using SmartHIS.Models;

namespace SmartHIS.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    // Start page: shows whether the database connection and tables are ready.
    // Use this to confirm each participant's copy works before the timer starts.
    public async Task<IActionResult> Index()
    {
        try
        {
            ViewBag.Connected = await _db.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            ViewBag.Connected = false;
            ViewBag.Error = ex.Message;
        }

        if (ViewBag.Connected == true)
        {
            try
            {
                ViewBag.PatientCount = await _db.Patients.CountAsync();
                ViewBag.MedicationCount = await _db.Medications.CountAsync();
                ViewBag.PrescriptionCount = await _db.Prescriptions.CountAsync();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Connected, but the tables are missing. Run database/smarthis_setup.sql. (" + ex.Message + ")";
            }
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
