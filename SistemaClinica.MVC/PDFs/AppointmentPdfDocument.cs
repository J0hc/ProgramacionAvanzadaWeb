using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaClinica.MVC.Models.Appointments;

namespace SistemaClinica.MVC.PDFs;

public class AppointmentPdfDocument : IDocument
{
    private readonly IEnumerable<AppointmentViewModel> _appointments;

    public AppointmentPdfDocument(
        IEnumerable<AppointmentViewModel> appointments)
    {
        _appointments = appointments;
    }

    public DocumentMetadata GetMetadata()
    {
        return new DocumentMetadata
        {
            Title = "Reporte de Citas",
            Author = "Sistema Clínica",
            Subject = "Listado de citas médicas"
        };
    }

    public DocumentSettings GetSettings()
    {
        return new DocumentSettings();
    }

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);

            page.DefaultTextStyle(
                TextStyle.Default.FontSize(10));

            page.Header()
                .Element(ComposeHeader);

            page.Content()
                .Element(ComposeContent);

            page.Footer()
                .AlignCenter()
                .Text(text =>
                {
                    text.Span("Sistema Clínica - ");
                    text.CurrentPageNumber();
                    text.Span(" / ");
                    text.TotalPages();
                });
        });
    }

    private void ComposeHeader(
        IContainer container)
    {
        container.Column(column =>
        {
            column.Item()
                .Text("SISTEMA CLÍNICA")
                .FontSize(20)
                .Bold();

            column.Item()
                .Text("Reporte de Citas Médicas")
                .FontSize(14)
                .SemiBold();

            column.Item()
                .PaddingTop(5)
                .LineHorizontal(1);
        });
    }

    private void ComposeContent(
        IContainer container)
    {
        container.PaddingTop(20)
            .Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(35);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(1.5f);
                });

                table.Header(header =>
                {
                    header.Cell()
                        .Element(HeaderCell)
                        .Text("ID");

                    header.Cell()
                        .Element(HeaderCell)
                        .Text("Paciente");

                    header.Cell()
                        .Element(HeaderCell)
                        .Text("Doctor");

                    header.Cell()
                        .Element(HeaderCell)
                        .Text("Fecha");
                });

                foreach (var appointment in _appointments)
                {
                    table.Cell()
                        .Element(BodyCell)
                        .Text(
                            appointment.Id.ToString());

                    table.Cell()
                        .Element(BodyCell)
                        .Text(
                            appointment.PatientName);

                    table.Cell()
                        .Element(BodyCell)
                        .Text(
                            appointment.DoctorName);

                    table.Cell()
                        .Element(BodyCell)
                        .Text(
                            appointment.AppointmentDate
                                .ToString("dd/MM/yyyy HH:mm"));
                }
            });
    }

    private static IContainer HeaderCell(
        IContainer container)
    {
        return container
            .Background("#1F4E78")
            .Padding(6)
            .DefaultTextStyle(
                TextStyle.Default
                    .FontColor("#FFFFFF")
                    .Bold());
    }

    private static IContainer BodyCell(
        IContainer container)
    {
        return container
            .BorderBottom(1)
            .BorderColor("#DDDDDD")
            .Padding(6);
    }
}