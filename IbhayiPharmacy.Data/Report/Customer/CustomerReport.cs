using IbhayiPharmacy.Data.Models.Customer;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace IbhayiPharmacy.Data.Report.Customer
{
    public class CustomerReport
    {
        private readonly CustomerReportDto _model;

        public CustomerReport(CustomerReportDto model)
        {
            _model = model;
        }

        public byte[] GeneratePdf()
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Header
                    page.Header()
                        .Text("IBhayi PHARMACY - Customer Report")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    // Content
                    page.Content().Column(col =>
                    {
                        col.Spacing(15);

                        col.Item().Text($"Customer: {_model.FullName}").Bold().FontSize(14);
                        col.Item().Text($"Email: {_model.Email}");
                        col.Item().Text($"Phone: {_model.Phone}");
                        col.Item().Text($"ID Number: {_model.IDNumber}");
                        col.Item().Text($"Report Date: {DateTime.Now:yyyy-MM-dd}");

                        // Allergies
                        col.Item().Text("Allergies").Bold().FontSize(16);
                        if (_model.Allergies.Any())
                        {
                            foreach (var allergy in _model.Allergies)
                                col.Item().Text($"• {allergy.Allergy}");
                        }
                        else
                        {
                            col.Item().Text("No recorded allergies.");
                        }

                        // Order Summary
                        col.Item().Text("Order Status Summary").Bold().FontSize(16);
                        if (_model.OrderSummary.Any())
                        {
                            foreach (var order in _model.OrderSummary)
                                col.Item().Text($"{order.Status}: {order.Count} orders");
                        }
                        else
                        {
                            col.Item().Text("No orders found.");
                        }

                        // Prescription Trends
                        col.Item().Text("Prescriptions by Month").Bold().FontSize(16);
                        if (_model.PrescriptionTrends.Any())
                        {
                            foreach (var trend in _model.PrescriptionTrends)
                                col.Item().Text($"{trend.Month}: {trend.PrescriptionCount} prescriptions");
                        }
                        else
                        {
                            col.Item().Text("No prescriptions found.");
                        }
                    });

                    // Footer
                    page.Footer()
                        .AlignCenter()
                        .Text($"Generated on {DateTime.Now:yyyy-MM-dd HH:mm}");
                });
            });

            return document.GeneratePdf();
        }
    }
}