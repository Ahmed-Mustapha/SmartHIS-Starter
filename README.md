# Smart HIS – Starter Project

ASP.NET Core MVC (.NET 8) + PostgreSQL starter for the **Medication Safety & Pregnancy Alert System** challenge.

All patient and medication records in `database/smarthis_setup.sql` are **fictional training data**.

## 1. Participants: open your own copy (about 3 minutes)

1. Sign in to your own GitHub account.
2. On this repository page, click **Use this template → Open in a codespace**.
3. Wait for the setup to finish (first time 2–3 minutes). It installs .NET 8, starts PostgreSQL 16
   and loads `database/smarthis_setup.sql` automatically.
4. In the terminal, run:

   ```bash
   dotnet run
   ```

5. Open the **Smart HIS** preview (port 5000). The home page should say *Connected* with
   8 patients, 13 medications and 1 prescription.

To submit: in the Source Control panel, click **Publish Branch** and choose a public repository.
Send the repository link to the judges.

## 2. Database

- The database runs inside your codespace, so every participant has their own.
- Connect from the terminal with `psql` (no password needed; settings come from environment variables).
- Reset the data at any time: `psql -f database/smarthis_setup.sql`
- The app reads `DATABASE_URL` first, then `PGHOST / PGPORT / PGDATABASE / PGUSER / PGPASSWORD`
  (see `Data/DatabaseConfig.cs`). No password is stored in the C# code.

## 3. What participants complete

Look for `TODO` in:

| File | Task |
|---|---|
| `Controllers/PrescriptionController.cs` | TODO 1–5: patient selection, medication search & selection, pregnancy warning logic, saving |
| `Views/Prescription/Index.cshtml` | Steps 1–4 of the screen, including the alert display |
| `Models/PrescriptionViewModel.cs` | Optional: reshape the data passed to the view |

Alert CSS classes are ready in `wwwroot/css/site.css`: `alert-danger`, `alert-warning`, `alert-info`, `alert-unknown`.

## 4. Test patients (for judges)

| Hospital no. | Gender | Pregnancy status | Expected behaviour |
|---|---|---|---|
| HN-0001, HN-0005 | Female | Pregnant | Alerts fire according to medication status |
| HN-0003, HN-0008 | Female | Unknown | Should prompt to verify pregnancy status – not treated as "safe" |
| HN-0002, HN-0006 | Female | Not Pregnant | No pregnancy alert |
| HN-0004, HN-0007 | Male | Not Applicable | No pregnancy alert |

| Medication status | Fictional examples |
|---|---|
| Warning | Teratozine, Fetovastin, Retinomax, Valprolex |
| Caution | Ibufenol, Cortiprane, Fluconix |
| No warning recorded | Paracetin, Amoxiclan, Ferrofol |
| Unknown | Novaprex, Zentrolam, Glucarex (some have NULL message/source on purpose) |

## Project structure

```text
SmartHIS/
├── Controllers/        HomeController.cs, PrescriptionController.cs
├── Models/             Patient.cs, Medication.cs, Prescription.cs (+ PrescriptionItem), PrescriptionViewModel.cs
├── Data/               ApplicationDbContext.cs, DatabaseConfig.cs
├── Views/              Home/, Prescription/Index.cshtml, Shared/_Layout.cshtml
├── wwwroot/            css/site.css, js/site.js
├── database/           smarthis_setup.sql
├── .devcontainer/      Codespaces setup (.NET 8 + PostgreSQL 16)
├── Program.cs
└── SmartHIS.csproj
```
