using Xunit;

namespace focal.Tests
{
    public class Method_id_292Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { var result = Method_id_292.FindDupCharsOp(""); Assert.Equal("", result); }
[Fact] public void TestNoDuplicatesReturnsEmpty() { var result = Method_id_292.FindDupCharsOp("abc"); Assert.Equal("", result); }
[Fact] public void TestAllDuplicatesReturnsAllCharsOnce() { var result = Method_id_292.FindDupCharsOp("aabbcc"); Assert.Contains('a', result); Assert.Contains('b', result); Assert.Contains('c', result); Assert.Equal(3, result.Length); }
[Fact] public void TestSingleDuplicateReturnsChar() { var result = Method_id_292.FindDupCharsOp("abca"); Assert.Contains('a', result); Assert.Single(result); }
[Fact] public void TestMultipleNonConsecutiveDuplicates() { var result = Method_id_292.FindDupCharsOp("abcdabc"); Assert.Contains('a', result); Assert.Contains('b', result); Assert.Contains('c', result); Assert.Equal(3, result.Length); }
[Fact] public void TestAllIdenticalCharsReturnsThatCharOnce() { var result = Method_id_292.FindDupCharsOp("aaaaa"); Assert.Equal("a", result); }
[Fact] public void TestInputWithSpecialCharacters() { var result = Method_id_292.FindDupCharsOp("a!b!c!"); Assert.Contains('!', result); Assert.Single(result); }

    }
}
