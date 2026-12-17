using Xunit;

namespace focal.Tests
{
    public class Method_id_422Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBitsToCharTrueTrueReturnsC() { bool a = true; bool b = true; char expected = 'C'; char result = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, result); }
[Fact] public void TestBitsToCharTrueFalseReturnsG() { bool a = true; bool b = false; char expected = 'G'; char result = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, result); }
[Fact] public void TestBitsToCharFalseTrueReturnsT() { bool a = false; bool b = true; char expected = 'T'; char result = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, result); }
[Fact] public void TestBitsToCharFalseFalseReturnsA() { bool a = false; bool b = false; char expected = 'A'; char result = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, result); }

    }
}
