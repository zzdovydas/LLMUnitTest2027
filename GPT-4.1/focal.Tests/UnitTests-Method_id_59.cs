using Xunit;

namespace focal.Tests
{
    public class Method_id_59Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("racecar", true)] [InlineData("hello", false)] public void TestPalindromeDetectionWithInput(string input, bool isPalindrome) { var inputLines = new Queue<string>(); inputLines.Enqueue(input); var output = new StringBuilder(); var originalOut = Console.Out; var originalIn = Console.In; try { Console.SetOut(new System.IO.StringWriter(output)); Console.SetIn(new System.IO.StringReader(input + "\n")); Method_id_59.Main(); var printed = output.ToString(); Assert.Contains("Enter a word:", printed); foreach(var c in input.Reverse()) { Assert.Contains(c.ToString(), printed); } foreach(var c in input) { Assert.Contains(c.ToString(), printed); } if (isPalindrome) { Assert.Contains("That is a Palindrome.", printed); } else { Assert.Contains("That is not a Palindrome.", printed); } } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }
[Fact] public void TestEmptyStringInputIsPalindrome() { var output = new StringBuilder(); var originalOut = Console.Out; var originalIn = Console.In; try { Console.SetOut(new System.IO.StringWriter(output)); Console.SetIn(new System.IO.StringReader("\n")); Method_id_59.Main(); var printed = output.ToString(); Assert.Contains("Enter a word:", printed); Assert.Contains("That is a Palindrome.", printed); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }
[Fact] public void TestSingleCharacterInputIsPalindrome() { var output = new StringBuilder(); var originalOut = Console.Out; var originalIn = Console.In; try { Console.SetOut(new System.IO.StringWriter(output)); Console.SetIn(new System.IO.StringReader("a\n")); Method_id_59.Main(); var printed = output.ToString(); Assert.Contains("Enter a word:", printed); Assert.Contains("a", printed); Assert.Contains("That is a Palindrome.", printed); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }
[Fact] public void TestCaseSensitivePalindrome() { var output = new StringBuilder(); var originalOut = Console.Out; var originalIn = Console.In; try { Console.SetOut(new System.IO.StringWriter(output)); Console.SetIn(new System.IO.StringReader("Racecar\n")); Method_id_59.Main(); var printed = output.ToString(); Assert.Contains("Enter a word:", printed); Assert.Contains("That is not a Palindrome.", printed); } finally { Console.SetOut(originalOut); Console.SetIn(originalIn); } }

    }
}
