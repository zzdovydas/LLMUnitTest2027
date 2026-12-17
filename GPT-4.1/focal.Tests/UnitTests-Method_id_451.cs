using Xunit;

namespace focal.Tests
{
    public class Method_id_451Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringNZero() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("", 0); Assert.Equal(string.Empty, stringWriter.ToString()); }
[Fact] public void TestEmptyStringNOne() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("", 1); Assert.Equal(string.Empty, stringWriter.ToString()); }
[Fact] public void TestStringOfLengthOneNOne() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("a", 1); Assert.Equal("a" + System.Environment.NewLine, stringWriter.ToString()); }
[Fact] public void TestStringOfLengthThreeNThree() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("abc", 3); var expected = "a" + System.Environment.NewLine + "b" + System.Environment.NewLine + "c" + System.Environment.NewLine + "ab" + System.Environment.NewLine + "bc" + System.Environment.NewLine + "abc" + System.Environment.NewLine; Assert.Equal(expected, stringWriter.ToString()); }
[Fact] public void TestStringShorterThanNGreaterThanLength() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("abc", 5); var expected = "a\nb\nc\nab\nbc\nabc\n".Replace("\n", System.Environment.NewLine); Assert.Equal(expected, stringWriter.ToString()); }
[Fact] public void TestNZeroWithNonEmptyString() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("abc", 0); Assert.Equal(string.Empty, stringWriter.ToString()); }
[Fact] public void TestNIsLessThanStringLength() { var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_451.FindAllCombinations("abcd", 2); var expected = "a" + System.Environment.NewLine + "b" + System.Environment.NewLine + "ab" + System.Environment.NewLine + "bc" + System.Environment.NewLine; Assert.Equal(expected, stringWriter.ToString()); }

    }
}
