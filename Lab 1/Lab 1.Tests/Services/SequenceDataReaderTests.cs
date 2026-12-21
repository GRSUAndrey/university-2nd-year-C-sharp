using System;
using System.IO;
using GeneticSearch.Services;
using Xunit;

namespace GeneticSearch.Tests.Services
{
    public class SequenceDataReaderTests
    {
        [Fact]
        public void ReadSequences_DecodesSequencesAndSkipsBlankOrMalformedLines()
        {
            string filePath = CreateTemporaryFile(
                "Protein A\tOrganism A\t3A2BC" + Environment.NewLine +
                Environment.NewLine +
                "Malformed line" + Environment.NewLine +
                "Protein B\tOrganism B\tABC" + Environment.NewLine);

            try
            {
                var reader = new SequenceDataReader(new RleService());
                var result = reader.ReadSequences(filePath);

                Assert.Equal(2, result.Count);
                Assert.Equal("Protein A", result[0].protein);
                Assert.Equal("Organism A", result[0].organism);
                Assert.Equal("AAABBC", result[0].amino_acids);
                Assert.Equal("ABC", result[1].amino_acids);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        [Fact]
        public void ReadSequences_ThrowsFileNotFoundExceptionForMissingFile()
        {
            string missingPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            var reader = new SequenceDataReader(new RleService());

            Assert.Throws<FileNotFoundException>(() => reader.ReadSequences(missingPath));
        }

        private static string CreateTemporaryFile(string contents)
        {
            string filePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
            File.WriteAllText(filePath, contents);
            return filePath;
        }
    }
}
