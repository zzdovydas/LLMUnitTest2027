using Xunit;

namespace focal.Tests
{
    public class Method_id_384Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseStringNormalInputPrintsReversed() { var originalOut = Console.Out; var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_384.reverseString("hello"); Assert.Equal("olleh" + Environment.NewLine, sw.ToString()); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestReverseStringEmptyStringPrintsEmptyLine() { var originalOut = Console.Out; var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_384.reverseString(string.Empty); Assert.Equal(Environment.NewLine, sw.ToString()); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestReverseStringSingleCharPrintsSameChar() { var originalOut = Console.Out; var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_384.reverseString("a"); Assert.Equal("a" + Environment.NewLine, sw.ToString()); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestReverseStringPalindromePrintsSame() { var originalOut = Console.Out; var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_384.reverseString("racecar"); Assert.Equal("racecar" + Environment.NewLine, sw.ToString()); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestReverseStringWithSpacesAndSymbolsPrintsReversed() { var originalOut = Console.Out; var sw = new System.IO.StringWriter(); Console.SetOut(sw); try { Method_id_384.reverseString("ab c!1"); Assert.Equal("1! cba" + Environment.NewLine, sw.ToString()); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestReverseStringNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_384.reverseString(null)); }

    }
}
