using Xunit;

namespace focal.Tests
{
    public class Method_id_291Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyInputReturnsEmptyString() { var result = Method_id_291.FindUniqueCharsOp(""); Assert.Equal("", result); }
[Fact] public void TestStringWithAllUniqueCharsReturnsSameString() { var result = Method_id_291.FindUniqueCharsOp("abc"); Assert.Contains('a', result); Assert.Contains('b', result); Assert.Contains('c', result); Assert.Equal(3, result.Length); }
[Fact] public void TestStringWithNoUniqueCharsReturnsEmptyString() { var result = Method_id_291.FindUniqueCharsOp("aabbcc"); Assert.Equal("", result); }
[Fact] public void TestStringWithSomeUniqueCharsReturnsOnlyUniqueChars() { var result = Method_id_291.FindUniqueCharsOp("aabccd"); Assert.Contains('b', result); Assert.Contains('d', result); Assert.Equal(2, result.Length); }
[Fact] public void TestStringWithRepeatsAndUniqueCharsOrder() { var result = Method_id_291.FindUniqueCharsOp("abac"); Assert.Contains('b', result); Assert.Equal(1, result.Length); }
[Fact] public void TestStringWithMixedCaseCharacters() { var result = Method_id_291.FindUniqueCharsOp("AaBbC"); Assert.Contains('A', result); Assert.Contains('a', result); Assert.Contains('B', result); Assert.Contains('b', result); Assert.Contains('C', result); Assert.Equal(5, result.Length); }
[Fact] public void TestStringWithSpecialCharacters() { var result = Method_id_291.FindUniqueCharsOp("a!b!c"); Assert.Contains('a', result); Assert.Contains('b', result); Assert.Contains('c', result); Assert.Equal(3, result.Length); }
[Fact] public void TestStringWithNumbersAndRepeat() { var result = Method_id_291.FindUniqueCharsOp("122345"); Assert.Contains('3', result); Assert.Contains('4', result); Assert.Contains('5', result); Assert.Equal(3, result.Length); }

    }
}
