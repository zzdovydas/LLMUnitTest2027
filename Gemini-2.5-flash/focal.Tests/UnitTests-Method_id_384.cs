using Xunit;

namespace focal.Tests
{
    public class Method_id_384Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { var originalConsoleOut = Console.Out; var stringWriter = new StringWriter(); Console.SetOut(stringWriter); string input = ""; string expectedOutput = ""; Method_id_384.reverseString(input); var actualOutput = stringWriter.ToString().TrimEnd(Environment.NewLine.ToCharArray()); Assert.Equal(expectedOutput, actualOutput); Console.SetOut(originalConsoleOut); }
[Fact] public void TestSingleCharacterStringReturnsSameCharacter() { var originalConsoleOut = Console.Out; var stringWriter = new StringWriter(); Console.SetOut(stringWriter); string input = "a"; string expectedOutput = "a"; Method_id_384.reverseString(input); var actualOutput = stringWriter.ToString().TrimEnd(Environment.NewLine.ToCharArray()); Assert.Equal(expectedOutput, actualOutput); Console.SetOut(originalConsoleOut); }
[Fact] public void TestNormalStringReversesCorrectly() { var originalConsoleOut = Console.Out; var stringWriter = new StringWriter(); Console.SetOut(stringWriter); string input = "abc"; string expectedOutput = "cba"; Method_id_384.reverseString(input); var actualOutput = stringWriter.ToString().TrimEnd(Environment.NewLine.ToCharArray()); Assert.Equal(expectedOutput, actualOutput); Console.SetOut(originalConsoleOut); }
[Fact] public void TestStringWithSpacesReversesCorrectly() { var originalConsoleOut = Console.Out; var stringWriter = new StringWriter(); Console.SetOut(stringWriter); string input = "hello world"; string expectedOutput = "dlrow olleh"; Method_id_384.reverseString(input); var actualOutput = stringWriter.ToString().TrimEnd(Environment.NewLine.ToCharArray()); Assert.Equal(expectedOutput, actualOutput); Console.SetOut(originalConsoleOut); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_384.reverseString(null)); }

    }
}
