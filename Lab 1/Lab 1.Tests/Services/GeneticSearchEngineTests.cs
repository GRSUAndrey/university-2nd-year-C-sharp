using System.Collections.Generic;
using GeneticSearch.Models;
using GeneticSearch.Services;
using Xunit;

namespace GeneticSearch.Tests.Services
{
    public class GeneticSearchEngineTests
    {
        private readonly GeneticSearchEngine _engine = new GeneticSearchEngine();

        [Fact]
        public void Search_ReturnsEverySequenceContainingQueryInOriginalOrder()
        {
            var dataset = new List<GeneticData>
            {
                CreateProtein("Protein A", "Organism A", "MKWVTF"),
                CreateProtein("Protein B", "Organism B", "AAAAAA"),
                CreateProtein("Protein C", "Organism C", "WVTFPL")
            };

            List<GeneticData> result = _engine.Search(dataset, "WVTF");

            Assert.Collection(
                result,
                item => Assert.Equal("Protein A", item.protein),
                item => Assert.Equal("Protein C", item.protein));
        }

        [Fact]
        public void Search_ReturnsEmptyListWhenNoSequenceMatches()
        {
            var dataset = new List<GeneticData>
            {
                CreateProtein("Protein A", "Organism A", "MKWVTF")
            };

            List<GeneticData> result = _engine.Search(dataset, "ZZZ");

            Assert.Empty(result);
        }

        [Theory]
        [InlineData("ABCDE", "ABCDE", 0)]
        [InlineData("ABCDE", "ABXDE", 1)]
        [InlineData("ABCDE", "ABC", 2)]
        [InlineData("ABCD", "AXY", 3)]
        public void CalculateDiff_CountsDifferentPositionsAndLengthDifference(
            string firstSequence,
            string secondSequence,
            int expected)
        {
            GeneticData first = CreateProtein("First", "Organism", firstSequence);
            GeneticData second = CreateProtein("Second", "Organism", secondSequence);

            int actual = _engine.CalculateDiff(first, second);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CalculateMode_ReturnsMostFrequentAminoAcid()
        {
            GeneticData protein = CreateProtein("Protein", "Organism", "AABBBCC");

            (char aa, int count) actual = _engine.CalculateMode(protein);

            Assert.Equal(('B', 3), actual);
        }

        [Fact]
        public void CalculateMode_UsesAlphabeticalOrderWhenSeveralAminoAcidsTie()
        {
            GeneticData protein = CreateProtein("Protein", "Organism", "CCBBAA");

            (char aa, int count) actual = _engine.CalculateMode(protein);

            Assert.Equal(('A', 2), actual);
        }

        private static GeneticData CreateProtein(string name, string organism, string sequence)
        {
            return new GeneticData
            {
                protein = name,
                organism = organism,
                amino_acids = sequence
            };
        }
    }
}
