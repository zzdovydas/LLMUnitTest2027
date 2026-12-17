using Xunit;

namespace focal.Tests
{
    public class Method_id_412Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyTextArrayReturnsEmptyResult() { string[] input = new string[0]; string[] result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] public void TestSingleSequenceReturnsConcatenatedString() { string[] input = new string[] { ">seq1", "AC", "GT" }; string[] result = Method_id_412.ReadFasta(input); Assert.Single(result); Assert.Equal("ACGT", result[0]); }
[Fact] public void TestMultipleSequencesReturnsArrayOfSequences() { string[] input = new string[] { ">seq1", "AC", "GT", ">seq2", "TGC" }; string[] result = Method_id_412.ReadFasta(input); Assert.Equal(2, result.Length); Assert.Equal("ACGT", result[0]); Assert.Equal("TGC", result[1]); }
[Fact] public void TestTextNotStartingWithHeaderReturnsEmptyResult() { string[] input = new string[] { "AC", "GT", ">seq2", "TGC" }; string[] result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] public void TestHeaderWithNoSequenceLinesReturnsEmptyString() { string[] input = new string[] { ">seq1", ">seq2", "A" }; string[] result = Method_id_412.ReadFasta(input); Assert.Equal(2, result.Length); Assert.Equal("", result[0]); Assert.Equal("A", result[1]); }

    }
}
