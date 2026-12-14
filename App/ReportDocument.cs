using System;
using System.IO;
using System.IO.Compression;

namespace WordTrainer;

internal static class ReportDocument
{
    internal static string Create(string template, string outputDirectory, Action<string> capture)
    {
        Directory.CreateDirectory(outputDirectory);
        string work = Path.Combine(outputDirectory, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try
        {
            capture(work);
            string draft = Path.Combine(work, "Report.docx");
            File.Copy(template, draft);
            File.SetAttributes(draft, FileAttributes.Normal);
            using (var zip = ZipFile.Open(draft, ZipArchiveMode.Update))
            {
                for (int i = 1; i <= 3; i++)
                {
                    string name = $"image{i}.png";
                    string part = "word/media/" + name;
                    var entry = zip.GetEntry(part) ??
                        throw new InvalidDataException($"В шаблоне отчёта отсутствует {name}.");
                    entry.Delete();
                    zip.CreateEntryFromFile(Path.Combine(work, name), part);
                }
            }
            string destination = Path.Combine(outputDirectory, "Report-with-screenshots.docx");
            if (File.Exists(destination))
                destination = Path.Combine(outputDirectory, $"Report-{DateTime.Now:yyyyMMdd-HHmmss-fff}.docx");
            File.Move(draft, destination);
            return destination;
        }
        finally
        {
            Directory.Delete(work, true);
        }
    }
}
