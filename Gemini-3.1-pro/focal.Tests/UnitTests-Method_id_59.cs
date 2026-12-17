using Xunit;

namespace focal.Tests
{
    public class Method_id_59Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMainWithPalindromePrintsIsPalindrome() { var originalIn = System.Console.In; var originalOut = System.Console.Out; try { using var stringReader = new System.IO.StringReader("racecar"); using var stringWriter = new System.IO.StringWriter(); System.Console.SetIn(stringReader); System.Console.SetOut(stringWriter); Method_id_59.Main(); Assert.Contains("That is a Palindrome.", stringWriter.ToString()); } finally { System.Console.SetIn(originalIn); System.Console.SetOut(originalOut); } }
[Fact] public void TestMainWithNonPalindromePrintsIsNotPalindrome() { var originalIn = System.Console.In; var originalOut = System.Console.Out; try { using var stringReader = new System.IO.StringReader("hello"); using var stringWriter = new System.IO.StringWriter(); System.Console.SetIn(stringReader); System.Console.SetOut(stringWriter); Method_id_59.Main(); Assert.Contains("That is not a Palindrome.", stringWriter.ToString()); } finally { System.Console.SetIn(originalIn); System.Console.SetOut(originalOut); } }
[Fact] public void TestMainWithNullInputThrowsNullReferenceException() { var originalIn = System.Console.In; var originalOut = System.Console.Out; try { using var stringReader = new System.IO.StringReader(string.Empty); System.Console.SetIn(stringReader); using var stringWriter = new System.IO.StringWriter(); System.Console.SetOut(stringWriter); Assert.Throws<System.NullReferenceException>(() => Method_id_59.Main()); } finally { System.Console.SetIn(originalIn); System.Console.SetOut(originalOut); } }
[Fact] public void TestMainWithEmptyStringPrintsIsPalindrome() { var originalIn = System.Console.In; var originalOut = System.Console.Out; try { using var stringReader = new System.IO.StringReader(System.Environment.NewLine); using var stringWriter = new System.IO.StringWriter(); System.Console.SetIn(stringReader); System.Console.SetOut(stringWriter); Method_id_59.Main(); Assert.Contains("That is a Palindrome.", stringWriter.ToString()); } finally { System.Console.SetIn(originalIn); System.Console.SetOut(originalOut); } }

    }
}
