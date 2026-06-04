using System.Diagnostics;
using System.IO;
using CarSalesSystem.Models;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;

namespace CarSalesSystem.Services
{
    public class PdfContractService
    {
        public void GenerateContract(
            Rental rental,
            Customer customer,
            Car car)
        {
            string folder =
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Contracts");

            Directory.CreateDirectory(folder);

            string filePath =
                Path.Combine(
                    folder,
                    $"Contract_{rental.Id}.pdf");

            PdfWriter writer =
                new PdfWriter(filePath);

            PdfDocument pdf =
                new PdfDocument(writer);

            Document document =
                new Document(pdf);

            document.Add(
                new Paragraph("CAR RENTAL CONTRACT")
                .SetFontSize(20));

            document.Add(
                new Paragraph(""));

            document.Add(
                new Paragraph(
                    $"Client: {customer.FullName}"));

            document.Add(
                new Paragraph(
                    $"Phone: {customer.PhoneNumber}"));

            document.Add(
                new Paragraph(
                    $"Car: {car.Brand} {car.Model}"));

            document.Add(
                new Paragraph(
                    $"Type: {rental.Type}"));

            document.Add(
                new Paragraph(
                    $"Start: {rental.StartDate:d}"));

            document.Add(
                new Paragraph(
                    $"End: {rental.EndDate:d}"));

            document.Add(
                new Paragraph(
                    $"Total Price: ${rental.TotalPrice}"));

            document.Add(
                new Paragraph(""));

            document.Add(
                new Paragraph(
                    "Client Signature: __________________"));

            document.Add(
                new Paragraph(
                    "Manager Signature: __________________"));

            document.Close();

            Process.Start(
                new ProcessStartInfo(filePath)
                {
                    UseShellExecute = true
                });
        }
    }
}