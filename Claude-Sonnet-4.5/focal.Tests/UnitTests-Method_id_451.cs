using Xunit;

namespace focal.Tests
{
    public class Method_id_451Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringWithZeroLength() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("", 0); Assert.Equal("", output.ToString()); }
[Fact] internal void TestSingleCharacterString() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("a", 1); var expected = "a" + Environment.NewLine; Assert.Equal(expected, output.ToString()); }
[Fact] internal void TestTwoCharacterString() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("ab", 2); var lines = output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(3, lines.Length); Assert.Contains("a", lines); Assert.Contains("b", lines); Assert.Contains("ab", lines); }
[Fact] internal void TestThreeCharacterString() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("abc", 3); var lines = output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(6, lines.Length); Assert.Contains("a", lines); Assert.Contains("b", lines); Assert.Contains("c", lines); Assert.Contains("ab", lines); Assert.Contains("bc", lines); Assert.Contains("abc", lines); }
[Fact] internal void TestLengthZeroWithNonEmptyString() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("test", 0); Assert.Equal("", output.ToString()); }
[Fact] internal void TestLengthLessThanStringLength() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("abcd", 2); var lines = output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(5, lines.Length); Assert.Contains("a", lines); Assert.Contains("b", lines); Assert.Contains("ab", lines); }
[Fact] internal void TestLengthGreaterThanStringLength() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("ab", 5); var lines = output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(3, lines.Length); }
[Fact] internal void TestStringWithSpecialCharacters() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("@#", 2); var lines = output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(3, lines.Length); Assert.Contains("@", lines); Assert.Contains("#", lines); Assert.Contains("@#", lines); }
[Fact] internal void TestStringWithNumbers() { var output = new System.IO.StringWriter(); Console.SetOut(output); Method_id_451.FindAllCombinations("123", 3); var lines = output.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries); Assert.Equal(6, lines.Length); Assert.Contains("1", lines); Assert.Contains("2", lines); Assert.Contains("3", lines); Assert.Contains("12", lines); Assert.Contains("23", lines); Assert.Contains("123", lines); }

    }
}
