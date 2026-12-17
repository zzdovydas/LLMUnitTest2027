using Xunit;

namespace focal.Tests
{
    public class Method_id_405Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyStringsReturnZero() { var first = string.Empty; var second = string.Empty; var result = Method_id_405.HammingDistance(first, second); Xunit.Assert.Equal(0m, result); }
[Fact] void TestIdenticalStringsReturnZero() { var first = "hello"; var second = "hello"; var result = Method_id_405.HammingDistance(first, second); Xunit.Assert.Equal(0m, result); }
[Fact] void TestDifferentCharactersReturnTheirCount() { var first = "abcde"; var second = "axcdy"; var result = Method_id_405.HammingDistance(first, second); Xunit.Assert.Equal(2m, result); }
[Fact] void TestDifferentLengthsThrowExpectedException() { var first = "abc"; var second = "ab"; var exception = Xunit.Assert.Throws<System.Exception>(() => Method_id_405.HammingDistance(first, second)); Xunit.Assert.Equal("Cannot compute Hamming distance - strings have different length", exception.Message); }
[Fact] void TestNullFirstStringThrowsNullReferenceException() { var first = (string)null; var second = "a"; Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_405.HammingDistance(first, second)); }
[Fact] void TestNullSecondStringThrowsNullReferenceException() { var first = "a"; var second = (string)null; Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_405.HammingDistance(first, second)); }

    }
}
