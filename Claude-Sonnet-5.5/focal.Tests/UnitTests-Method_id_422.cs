using Xunit;

namespace focal.Tests
{
    public class Method_id_422Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothTrueReturnsC() { char result = Method_id_422.BitsToChar(true, true); Assert.Equal('C', result); }
[Fact] public void TestATrueBFalseReturnsG() { char result = Method_id_422.BitsToChar(true, false); Assert.Equal('G', result); }
[Fact] public void TestAFalseBTrueReturnsT() { char result = Method_id_422.BitsToChar(false, true); Assert.Equal('T', result); }
[Fact] public void TestBothFalseReturnsA() { char result = Method_id_422.BitsToChar(false, false); Assert.Equal('A', result); }

    }
}
