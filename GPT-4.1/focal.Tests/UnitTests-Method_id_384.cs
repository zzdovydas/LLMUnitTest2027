using Xunit;

namespace focal.Tests
{
    public class Method_id_384Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseStringWithNormalStringPrintsReversed() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_384.reverseString("hello"); Console.SetOut(originalOut); Assert.Equal("olleh" + System.Environment.NewLine, stringWriter.ToString()); }
[Fact] public void TestReverseStringWithEmptyStringPrintsEmpty() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_384.reverseString(""); Console.SetOut(originalOut); Assert.Equal("" + System.Environment.NewLine, stringWriter.ToString()); }
[Fact] public void TestReverseStringWithSingleCharacter() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_384.reverseString("a"); Console.SetOut(originalOut); Assert.Equal("a" + System.Environment.NewLine, stringWriter.ToString()); }
[Fact] public void TestReverseStringWithWhitespaceString() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_384.reverseString(" abc "); Console.SetOut(originalOut); Assert.Equal(" cba " + System.Environment.NewLine, stringWriter.ToString()); }
[Fact] public void TestReverseStringWithSpecialCharacters() { var stringWriter = new System.IO.StringWriter(); var originalOut = Console.Out; Console.SetOut(stringWriter); Method_id_384.reverseString("he!lo$"); Console.SetOut(originalOut); Assert.Equal("$ol!eh" + System.Environment.NewLine, stringWriter.ToString()); }

    }
}
