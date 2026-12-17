using Xunit;

namespace focal.Tests
{
    public class Method_id_412Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyInputReturnsEmptyArray() { string[] input = new string[0]; var result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] public void TestFirstLineNotHeaderReturnsEmptyArray() { string[] input = new string[] { "ACGT", ">header" }; var result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] public void TestSingleHeaderWithoutSequenceReturnsEmptyString() { string[] input = new string[] { ">header" }; var result = Method_id_412.ReadFasta(input); Assert.Single(result); Assert.Equal("", result[0]); }
[Fact] public void TestSingleHeaderWithSingleSequenceLine() { string[] input = new string[] { ">header", "ACGT" }; var result = Method_id_412.ReadFasta(input); Assert.Single(result); Assert.Equal("ACGT", result[0]); }
[Fact] public void TestSingleHeaderWithMultipleSequenceLinesConcatenates() { string[] input = new string[] { ">header", "ACGT", "TTGA", "CC" }; var result = Method_id_412.ReadFasta(input); Assert.Single(result); Assert.Equal("ACGTTTGACC", result[0]); }
[Fact] public void TestMultipleRecordsReturnsSequencesInOrder() { string[] input = new string[] { ">h1", "AAA", "CCC", ">h2", "GGG", ">h3", "TTT", "AAA" }; var result = Method_id_412.ReadFasta(input); Assert.Equal(new string[] { "AAACCC", "GGG", "TTTAAA" }, result); }
[Fact] public void TestConsecutiveHeadersProduceEmptySequence() { string[] input = new string[] { ">h1", ">h2", "ACGT" }; var result = Method_id_412.ReadFasta(input); Assert.Equal(new string[] { "", "ACGT" }, result); }

    }
}
