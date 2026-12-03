using System.Windows.Forms;

namespace Lab6.Presentation;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        var database = new Lab6.DataAccess.JsonHospitalDatabase();
        var repository = new Lab6.Services.HospitalRepository(
            database.Patients,
            database.Departments,
            database.Employees,
            database.MedicalRecords);
        var service = new Lab6.Services.HospitalService(repository);
        service.EnsureDemoData();
        Application.Run(new MainForm(service, database.FilePath));
    }
}
