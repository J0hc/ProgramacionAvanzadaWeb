
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SistemaClinica.MVC.Models.Doctors;

namespace SistemaClinica.MVC.PDFs;

public class DoctorPdfDocument : IDocument
{
    private readonly IEnumerable<DoctorViewModel> _doctors;

    public DoctorPdfDocument(
        IEnumerable<DoctorViewModel> doctors)
    {
        _doctors = doctors;
    }

    public DocumentMetadata GetMetadata()
    {
        return new DocumentMetadata
        {
            Title = "Reporte de Doctores",
            Author = "Sistema Clínica",
            Subject = "Listado de doctores"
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
                .Text("Reporte de Doctores")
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
                    columns.ConstantColumn(50);
                    columns.RelativeColumn(2);
                    columns.RelativeColumn(2);
                });

                table.Header(header =>
                {
                    header.Cell()
                        .Element(HeaderCell)
                        .Text("ID");

                    header.Cell()
                        .Element(HeaderCell)
                        .Text("Nombre");

                    header.Cell()
                        .Element(HeaderCell)
                        .Text("Especialidad");
                });

                foreach (var doctor in _doctors)
                {
                    table.Cell()
                        .Element(BodyCell)
                        .Text(doctor.Id.ToString());

                    table.Cell()
                        .Element(BodyCell)
                        .Text(doctor.Name);

                    table.Cell()
                        .Element(BodyCell)
                        .Text(doctor.Specialty);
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