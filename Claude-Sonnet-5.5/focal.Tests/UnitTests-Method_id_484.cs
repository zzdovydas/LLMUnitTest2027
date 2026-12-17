using Xunit;

namespace focal.Tests
{
    public class Method_id_484Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestTwoByTwoArrayConcatenatesInRowOrder() { var instance = new Method_id_484(); var input = new string[,] { { "a", "b" }, { "c", "d" } }; var result = instance.Result(input); Assert.Equal("abcd", result); }
[Fact] public void TestZeroRowsArrayReturnsEmptyString() { var instance = new Method_id_484(); var input = new string[0, 3]; var result = instance.Result(input); Assert.Equal("", result); }
[Fact] public void TestZeroColumnsArrayReturnsEmptyString() { var instance = new Method_id_484(); var input = new string[3, 0]; var result = instance.Result(input); Assert.Equal("", result); }
[Fact] public void TestSingleElementArrayReturnsElement() { var instance = new Method_id_484(); var input = new string[,] { { "hello" } }; var result = instance.Result(input); Assert.Equal("hello", result); }
[Fact] public void TestNullElementsAreTreatedAsEmpty() { var instance = new Method_id_484(); var input = new string[,] { { "a", null }, { null, "b" } }; var result = instance.Result(input); Assert.Equal("ab", result); }
[Fact] public void TestNonSquareArrayConcatenatesAllElements() { var instance = new Method_id_484(); var input = new string[,] { { "1", "2", "3" }, { "4", "5", "6" } }; var result = instance.Result(input); Assert.Equal("123456", result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { var instance = new Method_id_484(); Assert.Throws<NullReferenceException>(() => instance.Result(null)); }

    }
}
