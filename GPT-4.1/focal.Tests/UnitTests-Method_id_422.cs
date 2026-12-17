using Xunit;

namespace focal.Tests
{
    public class Method_id_422Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BitsToCharReturnsCWhenABothTrue() { var result = Method_id_422.BitsToChar(true, true); Assert.Equal('C', result); }
[Fact] public void BitsToCharReturnsGWhenATrueBFalse() { var result = Method_id_422.BitsToChar(true, false); Assert.Equal('G', result); }
[Fact] public void BitsToCharReturnsTWhenAFalseBTrue() { var result = Method_id_422.BitsToChar(false, true); Assert.Equal('T', result); }
[Fact] public void BitsToCharReturnsAWhenBothFalse() { var result = Method_id_422.BitsToChar(false, false); Assert.Equal('A', result); }

    }
}
