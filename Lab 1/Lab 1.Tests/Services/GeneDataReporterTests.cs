using System.IO;
using GeneticSearch.Models;
using GeneticSearch.Services;
using Xunit;

namespace GeneticSearch.Tests.Services
{
    public class GeneDataReporterTests
    {
        private readonly GeneDataReporter _reporter = new GeneDataReporter();

        [Fact]
        public void WriteHeader_WritesAuthorTitleAndSeparator()
        {
            using var writer = new StringWriter();

            _reporter.WriteHeader(writer, "Test Author");

            Assert.Contains("Test Author", writer.ToString());
            Assert.Contains("Genetic Searching", writer.ToString());
        }

        [Fact]
        public void WriteSearch_WritesNotFoundWhenThereAreNoMatches()
        {
            using var writer = new StringWriter();

            _reporter.WriteSearch(writer, 1, "XYZ", new System.Collections.Generic.List<GeneticData>());

            Assert.Contains("001   search   XYZ", writer.ToString());
            Assert.Contains("NOT FOUND", writer.ToString());
        }

        [Fact]
        public void WriteDiff_WritesDifferenceValueWhenBothProteinsExist()
        {
            using var writer = new StringWriter();
            GeneticData first = new GeneticData { protein = "First", organism = "A", amino_acids = "ABC" };
            GeneticData second = new GeneticData { protein = "Second", organism = "B", amino_acids = "ADC" };

            _reporter.WriteDiff(writer, 2, "First", "Second", first, second, 1);

            Assert.Contains("002   diff   First   Second", writer.ToString());
            Assert.Contains("amino-acids difference:", writer.ToString());
            Assert.Contains(System.Environment.NewLine + "1" + System.Environment.NewLine, writer.ToString());
        }

        [Fact]
        public void WriteMode_WritesMissingProteinMessage()
        {
            using var writer = new StringWriter();

            _reporter.WriteMode(writer, 3, "Unknown", null, null);

            Assert.Contains("MISSING: Unknown", writer.ToString());
        }
    }
}
