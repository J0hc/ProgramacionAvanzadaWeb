using SistemaClinica.MVC.Models.Patient;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace SistemaClinica.MVC.PDFs;

public class PatientPdfDocument : IDocument
{
    private readonly IEnumerable<PatientViewModel> _patients;

    public PatientPdfDocument(
        IEnumerable<PatientViewModel> patients)
    {
        _patients = patients;
    }

    public DocumentMetadata GetMetadata()
    {
        return new DocumentMetadata
        {
            Title = "Reporte de Pacientes",
            Author = "Sistema Clínica",
            Subject = "Listado de pacientes"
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
                .Text("Reporte de Pacientes")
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
                    columns.RelativeColumn(1.5f);
                    columns.RelativeColumn(1.3f);
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell().Element(HeaderCell)
                        .Text("ID");

                    header.Cell().Element(HeaderCell)
                        .Text("Nombre");

                    header.Cell().Element(HeaderCell)
                        .Text("Identificación");

                    header.Cell().Element(HeaderCell)
                        .Text("Teléfono");

                    header.Cell().Element(HeaderCell)
                        .Text("Correo");
                });

                foreach (var patient in _patients)
                {
                    table.Cell()
                        .Element(BodyCell)
                        .Text(patient.Id.ToString());

                    table.Cell()
                        .Element(BodyCell)
                        .Text(patient.Name);

                    table.Cell()
                        .Element(BodyCell)
                        .Text(patient.Identification);

                    table.Cell()
                        .Element(BodyCell)
                        .Text(patient.Phone);

                    table.Cell()
                        .Element(BodyCell)
                        .Text(patient.Email);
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