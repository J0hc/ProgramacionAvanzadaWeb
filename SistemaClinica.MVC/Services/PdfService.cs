using QuestPDF.Fluent;
using SistemaClinica.MVC.Models.Appointments;
using SistemaClinica.MVC.Models.Doctors;
using SistemaClinica.MVC.Models.Patient;
using SistemaClinica.MVC.PDFs;

namespace SistemaClinica.MVC.Services;

public class PdfService
{
    public byte[] GeneratePatientsPdf(
        IEnumerable<PatientViewModel> patients)
    {
        var document =
            new PatientPdfDocument(patients);

        return document.GeneratePdf();
    }

    public byte[] GenerateDoctorsPdf(
        IEnumerable<DoctorViewModel> doctors)
    {
        var document =
            new DoctorPdfDocument(doctors);

        return document.GeneratePdf();
    }

    public byte[] GenerateAppointmentsPdf(
        IEnumerable<AppointmentViewModel> appointments)
    {
        var document =
            new AppointmentPdfDocument(appointments);

        return document.GeneratePdf();
    }
}