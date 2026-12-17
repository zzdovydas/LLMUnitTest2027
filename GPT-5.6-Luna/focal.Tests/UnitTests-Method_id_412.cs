using Xunit;

namespace focal.Tests
{
    public class Method_id_412Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullInputThrowsNullReferenceException() { string[] input = null; System.Action act = () => Method_id_412.ReadFasta(input); Assert.Throws<System.NullReferenceException>(act); }
[Fact] void TestEmptyInputReturnsEmptyArray() { string[] input = new string[0]; string[] result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] void TestFirstLineWithoutHeaderReturnsEmptyArray() { string[] input = new[] { "ATGC" }; string[] result = Method_id_412.ReadFasta(input); Assert.Empty(result); }
[Fact] void TestHeaderWithoutSequenceReturnsEmptySequence() { string[] input = new[] { ">header" }; string[] result = Method_id_412.ReadFasta(input); Assert.Equal(new[] { "" }, result); }
[Fact] void TestSingleRecordConcatenatesSequenceLines() { string[] input = new[] { ">header", "AT", "GC" }; string[] result = Method_id_412.ReadFasta(input); Assert.Equal(new[] { "ATGC" }, result); }
[Fact] void TestMultipleRecordsConcatenatesEachRecord() { string[] input = new[] { ">first", "AT", ">second", "CG" }; string[] result = Method_id_412.ReadFasta(input); Assert.Equal(new[] { "AT", "CG" }, result); }
[Fact] void TestAdjacentHeadersReturnEmptyRecord() { string[] input = new[] { ">first", ">second" }; string[] result = Method_id_412.ReadFasta(input); Assert.Equal(new[] { "", "" }, result); }
[Fact] void TestEmptyLineThrowsIndexOutOfRangeException() { string[] input = new[] { "" }; System.Action act = () => Method_id_412.ReadFasta(input); Assert.Throws<System.IndexOutOfRangeException>(act); }

    }
}
