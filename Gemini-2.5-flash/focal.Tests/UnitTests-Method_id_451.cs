using Xunit;

namespace focal.Tests
{
    public class Method_id_451Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestStringLengthEqualsN() { var originalOut = Console.Out; using var sw = new StringWriter(); Console.SetOut(sw); Method_id_451.FindAllCombinations("abc", 3); Console.SetOut(originalOut); var expectedOutput = string.Join(Environment.NewLine, "a", "b", "c", "ab", "bc", "abc") + Environment.NewLine; Assert.Equal(expectedOutput, sw.ToString()); }
[Fact] public void TestNGreaterThanStringLengthThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_451.FindAllCombinations("ab", 3)); }
[Fact] public void TestEmptyStringNZeroNoOutput() { var originalOut = Console.Out; using var sw = new StringWriter(); Console.SetOut(sw); Method_id_451.FindAllCombinations("", 0); Console.SetOut(originalOut); Assert.Empty(sw.ToString()); }
[Fact] public void TestEmptyStringNPositiveThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_451.FindAllCombinations("", 1)); }
[Fact] public void TestNZeroWithNonEmptyStringNoOutput() { var originalOut = Console.Out; using var sw = new StringWriter(); Console.SetOut(sw); Method_id_451.FindAllCombinations("hello", 0); Console.SetOut(originalOut); Assert.Empty(sw.ToString()); }
[Fact] public void TestSingleCharacterStringNOne() { var originalOut = Console.Out; using var sw = new StringWriter(); Console.SetOut(sw); Method_id_451.FindAllCombinations("Z", 1); Console.SetOut(originalOut); var expectedOutput = "Z" + Environment.NewLine; Assert.Equal(expectedOutput, sw.ToString()); }

    }
}
