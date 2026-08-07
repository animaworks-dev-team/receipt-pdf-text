using System;
using System.IO;
using System.Text;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

class Program
{
    static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: receipt-pdf-text <pdf-path>");
            return 1;
        }

        var path = args[0];
        if (!File.Exists(path))
        {
            Console.Error.WriteLine($"File not found: {path}");
            return 1;
        }

        try
        {
            var sb = new StringBuilder();
            using (var doc = new PdfDocument(new PdfReader(path)))
            {
                for (int i = 1; i <= doc.GetNumberOfPages(); i++)
                {
                    var strategy = new LocationTextExtractionStrategy();
                    sb.AppendLine(PdfTextExtractor.GetTextFromPage(doc.GetPage(i), strategy));
                }
            }

            var utf8NoBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
            Console.OutputEncoding = utf8NoBom;
            using (var stdout = Console.OpenStandardOutput())
            {
                var bytes = utf8NoBom.GetBytes(sb.ToString());
                stdout.Write(bytes, 0, bytes.Length);
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"PDF extraction failed: {ex.Message}");
            return 2;
        }
    }
}
