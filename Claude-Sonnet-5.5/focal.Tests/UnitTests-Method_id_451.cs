using Xunit;

namespace focal.Tests
{
    public class Method_id_451Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindAllCombinationsPrintsAllSubstrings() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_451.FindAllCombinations("abc", 3); } finally { Console.SetOut(originalOut); } var expected = string.Join(Environment.NewLine, new[] { "a", "b", "c", "ab", "bc", "abc" }) + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }
[Fact] public void TestFindAllCombinationsZeroLengthPrintsNothing() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_451.FindAllCombinations("abc", 0); } finally { Console.SetOut(originalOut); } Assert.Equal(string.Empty, writer.ToString()); }
[Fact] public void TestFindAllCombinationsSingleCharacter() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_451.FindAllCombinations("x", 1); } finally { Console.SetOut(originalOut); } Assert.Equal("x" + Environment.NewLine, writer.ToString()); }
[Fact] public void TestFindAllCombinationsEmptyStringWithZeroLength() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_451.FindAllCombinations("", 0); } finally { Console.SetOut(originalOut); } Assert.Equal(string.Empty, writer.ToString()); }
[Fact] public void TestFindAllCombinationsNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_451.FindAllCombinations(null, 1)); }
[Fact] public void TestFindAllCombinationsLengthGreaterThanStringThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_451.FindAllCombinations("ab", 3)); }
[Fact] public void TestFindAllCombinationsPartialLength() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_451.FindAllCombinations("abcd", 2); } finally { Console.SetOut(originalOut); } var expected = string.Join(Environment.NewLine, new[] { "a", "b", "c", "d", "ab", "bc", "cd" }) + Environment.NewLine; Assert.Equal(expected, writer.ToString()); }

    }
}
