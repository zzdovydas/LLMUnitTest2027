using Xunit;

namespace focal.Tests
{
    public class Method_id_366Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyStringsReturnZero() { var first = string.Empty; var second = string.Empty; var result = Method_id_366.Calculate(first, second); Assert.Equal(0, result); }
[Fact] void TestEqualStringsReturnZero() { var first = "hello"; var second = "hello"; var result = Method_id_366.Calculate(first, second); Assert.Equal(0, result); }
[Fact] void TestStringsWithMatchingAndDifferentCharactersReturnDistance() { var first = "abcde"; var second = "abXdy"; var result = Method_id_366.Calculate(first, second); Assert.Equal(2, result); }
[Fact] void TestCompletelyDifferentStringsReturnTheirLength() { var first = "abc"; var second = "XYZ"; var result = Method_id_366.Calculate(first, second); Assert.Equal(3, result); }
[Fact] void TestDifferentLengthsThrowArgumentException() { var first = "abc"; var second = "ab"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(first, second)); }
[Fact] void TestNullFirstStringThrowsNullReferenceException() { string first = null; var second = "abc"; Assert.Throws<NullReferenceException>(() => Method_id_366.Calculate(first, second)); }
[Fact] void TestNullSecondStringThrowsNullReferenceException() { var first = "abc"; string second = null; Assert.Throws<NullReferenceException>(() => Method_id_366.Calculate(first, second)); }

    }
}
