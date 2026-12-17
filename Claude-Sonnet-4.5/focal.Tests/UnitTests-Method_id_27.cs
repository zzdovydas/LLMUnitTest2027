using Xunit;

namespace focal.Tests
{
    public class Method_id_27Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestValidIntegerInputFollowedByStringReturnsArray() { var input = new StringReader("5\n10\n15\nabc\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Equal(3, result.Length); Assert.Equal(5, result[0]); Assert.Equal(10, result[1]); Assert.Equal(15, result[2]); }
[Fact] public void TestImmediateStringInputReturnsEmptyArray() { var input = new StringReader("abc\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Empty(result); }
[Fact] public void TestSingleValidIntegerThenStringReturnsArrayWithOneElement() { var input = new StringReader("42\nstop\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Single(result); Assert.Equal(42, result[0]); }
[Fact] public void TestNegativeIntegersFollowedByStringReturnsArray() { var input = new StringReader("-5\n-10\nquit\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Equal(2, result.Length); Assert.Equal(-5, result[0]); Assert.Equal(-10, result[1]); }
[Fact] public void TestZeroInputFollowedByStringReturnsArrayWithZero() { var input = new StringReader("0\nend\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Single(result); Assert.Equal(0, result[0]); }
[Fact] public void TestMixedValidAndInvalidInputReturnsValidIntegers() { var input = new StringReader("1\n2\n3\ninvalid\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Equal(3, result.Length); Assert.Equal(1, result[0]); Assert.Equal(2, result[1]); Assert.Equal(3, result[2]); }
[Fact] public void TestMaxIntValueFollowedByStringReturnsArray() { var input = new StringReader("2147483647\nstop\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Single(result); Assert.Equal(2147483647, result[0]); }
[Fact] public void TestMinIntValueFollowedByStringReturnsArray() { var input = new StringReader("-2147483648\nstop\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Single(result); Assert.Equal(-2147483648, result[0]); }
[Fact] public void TestEmptyStringInputReturnsEmptyArray() { var input = new StringReader("\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Empty(result); }
[Fact] public void TestMultipleValidIntegersThenStringReturnsAllIntegers() { var input = new StringReader("1\n2\n3\n4\n5\ndone\n"); Console.SetIn(input); var output = new StringWriter(); Console.SetOut(output); var result = Method_id_27.GetInputArray(); Assert.Equal(5, result.Length); Assert.Equal(1, result[0]); Assert.Equal(5, result[4]); }

    }
}
