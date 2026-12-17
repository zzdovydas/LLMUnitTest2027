using Xunit;

namespace focal.Tests
{
    public class Method_id_412Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyInputReturnsEmptyArray() { var input = new string[0]; var result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] public void TestInputWithoutHeadersReturnsEmptyArray() { var input = new[] {"ACGT", "TGCA"}; var result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] public void TestSingleSequence() { var input = new[] {">seq1", "ACGT", "TGCA"}; var result = Method_id_412.ReadFasta(input); Assert.Single(result); Assert.Equal("ACGTTGCA", result[0]); }
[Fact] public void TestMultipleSequences() { var input = new[] {">seq1", "ACGT", ">seq2", "TGCA"}; var result = Method_id_412.ReadFasta(input); Assert.Equal(2, result.Length); Assert.Equal("ACGT", result[0]); Assert.Equal("TGCA", result[1]); }
[Fact] public void TestSequenceWithEmptyLinesBetweenHeaders() { var input = new[] {">seq1", ">seq2", "A", "B"}; var result = Method_id_412.ReadFasta(input); Assert.Equal(2, result.Length); Assert.Equal("", result[0]); Assert.Equal("AB", result[1]); }
[Fact] public void TestSequenceEndsWithHeaderOnly() { var input = new[] {">seq1", "ATG", ">seq2"}; var result = Method_id_412.ReadFasta(input); Assert.Equal(2, result.Length); Assert.Equal("ATG", result[0]); Assert.Equal("", result[1]); }

    }
}
