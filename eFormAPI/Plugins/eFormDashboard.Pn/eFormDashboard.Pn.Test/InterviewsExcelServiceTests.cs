using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using eFormDashboard.Pn.Infrastructure.Models.Dashboards.Export;
using eFormDashboard.Pn.Services.InterviewsExcelService;
using NUnit.Framework;

namespace eFormDashboard.Pn.Test
{
    /// <summary>
    /// Reads the exported file as plain zip and XML, so the tests hold whichever library writes it.
    /// </summary>
    [TestFixture]
    public class InterviewsExcelServiceTests
    {
        private static readonly XNamespace Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private string _file;

        [SetUp]
        public void SetUp() => _file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xlsx");

        [TearDown]
        public void TearDown() => File.Delete(_file);

        [Test]
        public void Export_WritesAHeaderRowAndOneRowPerInterview()
        {
            var rows = Export(
                new InterviewsExportModel
                {
                    Id = 7,
                    Date = new DateTime(2021, 3, 14, 9, 5, 0),
                    Question = "How was it?",
                    FilterQuestion = "Department",
                    FilterAnswer = "Kitchen",
                    Tag = "Odense",
                    Comments = "Godt – æøå <ok>"
                },
                new InterviewsExportModel { Id = 8, Comments = "Second" });

            Assert.That(rows.Count, Is.EqualTo(3));
            Assert.That(rows[0].Values, Is.EqualTo(new[]
                { "Id", "Date", "Question", "Filter Question", "Filter Answer", "Tag", "Comments" }));
            Assert.That(rows[1].Values, Is.EqualTo(new[]
                { "7", "2021-03-14 09:05:00", "How was it?", "Department", "Kitchen", "Odense", "Godt – æøå <ok>" }));
            Assert.That(rows[2]["A3"], Is.EqualTo("8"));
            Assert.That(rows[2]["G3"], Is.EqualTo("Second"), "empty cells must not shift later columns");
        }

        [Test]
        public void Export_KeepsACommentThatLooksLikeAFormulaAsText()
        {
            var rows = Export(new InterviewsExportModel { Id = 1, Comments = "=1+1" });

            Assert.That(rows[1]["G2"], Is.EqualTo("=1+1"));
        }

        private List<Dictionary<string, string>> Export(params InterviewsExportModel[] interviews)
        {
            var written = new InterviewsExcelService(null)
                .WriteInterviewsExportToExcelFile(interviews.ToList(), _file);
            Assert.That(written, Is.True);

            using (var zip = ZipFile.OpenRead(_file))
            {
                var sharedStrings = Load(zip, "sharedStrings.xml").Descendants(Main + "si").Select(x => x.Value).ToList();
                return Load(zip, "sheet1.xml").Descendants(Main + "row")
                    .Select(row => row.Elements(Main + "c")
                        .Where(cell => cell.Element(Main + "v") != null)
                        .ToDictionary(cell => (string)cell.Attribute("r"), cell =>
                        {
                            Assert.That(cell.Element(Main + "f"), Is.Null, "no cell may be a formula");
                            var value = cell.Element(Main + "v").Value;
                            return (string)cell.Attribute("t") == "s" ? sharedStrings[int.Parse(value)] : value;
                        }))
                    .ToList();
            }
        }

        private static XDocument Load(ZipArchive zip, string name)
        {
            using (var stream = zip.Entries.Single(x => x.Name == name).Open())
            {
                return XDocument.Load(stream);
            }
        }
    }
}
