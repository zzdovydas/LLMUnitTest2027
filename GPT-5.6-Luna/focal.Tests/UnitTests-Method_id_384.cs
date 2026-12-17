using Xunit;

namespace focal.Tests
{
    public class Method_id_384Tests
    {
        // Generated tests will be inserted below.
        [Xunit.Fact] public void TestReversesTypicalString() { var input = "hello"; var output = new System.IO.StringWriter(); var original = System.Console.Out; try { System.Console.SetOut(output); Method_id_384.reverseString(input); Xunit.Assert.Equal("olleh" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(original); } }
[Xunit.Fact] public void TestEmptyStringWritesOnlyNewLine() { var input = string.Empty; var output = new System.IO.StringWriter(); var original = System.Console.Out; try { System.Console.SetOut(output); Method_id_384.reverseString(input); Xunit.Assert.Equal(System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(original); } }
[Xunit.Fact] public void TestSingleCharacterStringWritesSameCharacter() { var input = "A"; var output = new System.IO.StringWriter(); var original = System.Console.Out; try { System.Console.SetOut(output); Method_id_384.reverseString(input); Xunit.Assert.Equal("A" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(original); } }
[Xunit.Fact] public void TestStringWithSpacesAndPunctuationIsReversed() { var input = "A B!"; var output = new System.IO.StringWriter(); var original = System.Console.Out; try { System.Console.SetOut(output); Method_id_384.reverseString(input); Xunit.Assert.Equal("!B A" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(original); } }
[Xunit.Fact] public void TestUnicodeStringIsReversedByCharacters() { var input = "café"; var output = new System.IO.StringWriter(); var original = System.Console.Out; try { System.Console.SetOut(output); Method_id_384.reverseString(input); Xunit.Assert.Equal("éfac" + System.Environment.NewLine, output.ToString()); } finally { System.Console.SetOut(original); } }
[Xunit.Fact] public void TestNullStringThrowsNullReferenceException() { var original = System.Console.Out; try { Xunit.Assert.Throws<System.NullReferenceException>(() => Method_id_384.reverseString(null)); } finally { System.Console.SetOut(original); } }

    }
}
