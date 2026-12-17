using Xunit;

namespace focal.Tests
{
    public class Method_id_412Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReadFastaNullInputThrowsNullReferenceException() { string[] text = null; Assert.Throws<NullReferenceException>(() => Method_id_412.ReadFasta(text)); }
[Fact] public void TestReadFastaEmptyArrayReturnsEmpty() { string[] text = new string[0]; string[] result = Method_id_412.ReadFasta(text); Assert.Empty(result); }
[Fact] public void TestReadFastaNoFastaHeadersReturnsEmpty() { string[] text = { 
[Fact] public void TestReadFastaSingleEntrySingleSequenceLine() { string[] text = { ">seq1", "ATGC" }; string[] result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("ATGC", result[0]); }
[Fact] public void TestReadFastaSingleEntryMultipleSequenceLines() { string[] text = { ">seq1", "ATGC", "GCTA" }; string[] result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("ATGCGCTA", result[0]); }
[Fact] public void TestReadFastaMultipleEntries() { string[] text = { ">seq1", "ATGC", ">seq2", "GCTA" }; string[] result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("ATGC", result[0]); Assert.Equal("GCTA", result[1]); }
[Fact] public void TestReadFastaMultipleEntriesMultipleLinesEach() { string[] text = { ">seq1", "ATG", "C", ">seq2", "GCT", "A" }; string[] result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("ATGC", result[0]); Assert.Equal("GCTA", result[1]); }
[Fact] public void TestReadFastaHeaderOnlyEntry() { string[] text = { ">seq1" }; string[] result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("", result[0]); }
[Fact] public void TestReadFastaMultipleHeaderOnlyEntries() { string[] text = { ">seq1", ">seq2" }; string[] result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("", result[0]); Assert.Equal("", result[1]); }
[Fact] public void TestReadFastaMixedHeaderAndSequenceOnly() { string[] text = { ">seq1", ">seq2", "ATGC" }; string[] result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("", result[0]); Assert.Equal("ATGC", result[1]); }
[Fact] public void TestReadFastaSequenceContainsEmptyLine() { string[] text = { ">seq1", "ATGC", "", "GCTA" }; string[] result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("ATGCGCTA", result[0]); }
[Fact] public void TestReadFastaInputEndsWithHeader() { string[] text = { ">seq1", "ATGC", ">seq2" }; string[] result = Method_id_412.ReadFasta(text); Assert.Equal(2, result.Length); Assert.Equal("ATGC", result[0]); Assert.Equal("", result[1]); }
[Fact] public void TestReadFastaLineContainsGreaterThanSign() { string[] text = { ">seq1", "AT>GC" }; string[] result = Method_id_412.ReadFasta(text); Assert.Single(result); Assert.Equal("AT>GC", result[0]); }

    }
}
