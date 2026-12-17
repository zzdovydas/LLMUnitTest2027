using Xunit;

namespace focal.Tests
{
    public class Method_id_412Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsEmptyArray() { var result = Method_id_412.ReadFasta(new string[0]); Assert.Empty(result); }
[Fact] public void TestSingleSequenceWithHeader() { var text = new string[] { ">header1", "ATCG", "GCTA" }; var result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("ATCGGCTA", result[0]); }
[Fact] public void TestMultipleSequencesWithHeaders() { var text = new string[] { ">header1", "ATCG", ">header2", "GCTA", "TTAA" }; var result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("ATCG", result[0]); Assert.Equal("GCTATTAA", result[1]); }
[Fact] public void TestHeaderOnlyNoSequence() { var text = new string[] { ">header1" }; var result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("", result[0]); }
[Fact] public void TestMultipleHeadersNoSequences() { var text = new string[] { ">header1", ">header2", ">header3" }; var result = Method_id_412.ReadFasta(text); Assert.Equal(3, result.Length); Assert.Equal("", result[0]); Assert.Equal("", result[1]); Assert.Equal("", result[2]); }
[Fact] public void TestNoHeaderAtStart() { var text = new string[] { "ATCG", "GCTA" }; var result = Method_id_412.ReadFasta(text); Assert.Empty(result); }
[Fact] public void TestMixedHeadersAndNonHeaders() { var text = new string[] { ">header1", "ATCG", "GCTA", ">header2", "TTAA" }; var result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("ATCGGCTA", result[0]); Assert.Equal("TTAA", result[1]); }
[Fact] public void TestSingleLineSequence() { var text = new string[] { ">header1", "ATCG" }; var result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("ATCG", result[0]); }
[Fact] public void TestEmptyStringSequences() { var text = new string[] { ">header1", "", "", ">header2", "" }; var result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("", result[0]); Assert.Equal("", result[1]); }
[Fact] public void TestConsecutiveHeaders() { var text = new string[] { ">header1", ">header2", "ATCG" }; var result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("", result[0]); Assert.Equal("ATCG", result[1]); }
[Fact] public void TestThreeSequencesWithVaryingLengths() { var text = new string[] { ">seq1", "A", "T", ">seq2", "G", ">seq3", "C", "C", "C" }; var result = Method_id_412.ReadFasta(text); Assert.Equal(3, result.Length); Assert.Equal("AT", result[0]); Assert.Equal("G", result[1]); Assert.Equal("CCC", result[2]); }

    }
}
