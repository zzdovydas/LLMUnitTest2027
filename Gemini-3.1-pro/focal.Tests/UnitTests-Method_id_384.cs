using Xunit;

namespace focal.Tests
{
    public class Method_id_384Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNormalStringReversesCorrectly() { var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Method_id_384.reverseString("hello"); Assert.Equal("olleh" + System.Environment.NewLine, sw.ToString()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void TestEmptyStringOutputsNewLine() { var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Method_id_384.reverseString(""); Assert.Equal(System.Environment.NewLine, sw.ToString()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<System.NullReferenceException>(() => Method_id_384.reverseString(null)); }
[Fact] public void TestSingleCharacterStringOutputsCharacterAndNewLine() { var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Method_id_384.reverseString("a"); Assert.Equal("a" + System.Environment.NewLine, sw.ToString()); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void TestStringWithSpacesReversesCorrectly() { var originalOut = System.Console.Out; using var sw = new System.IO.StringWriter(); System.Console.SetOut(sw); try { Method_id_384.reverseString("a b c"); Assert.Equal("c b a" + System.Environment.NewLine, sw.ToString()); } finally { System.Console.SetOut(originalOut); } }

    }
}
