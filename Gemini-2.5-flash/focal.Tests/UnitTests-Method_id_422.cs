using Xunit;

namespace focal.Tests
{
    public class Method_id_422Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void BitsToCharReturnsCWhenATrueBTrue() { char expected = 'C'; char actual = Method_id_422.BitsToChar(true, true); Assert.Equal(expected, actual); }
[Fact] public void BitsToCharReturnsGWhenATrueBFalse() { char expected = 'G'; char actual = Method_id_422.BitsToChar(true, false); Assert.Equal(expected, actual); }
[Fact] public void BitsToCharReturnsTWhenAFalseBTrue() { char expected = 'T'; char actual = Method_id_422.BitsToChar(false, true); Assert.Equal(expected, actual); }
[Fact] public void BitsToCharReturnsAWhenAFalseBFalse() { char expected = 'A'; char actual = Method_id_422.BitsToChar(false, false); Assert.Equal(expected, actual); }

    }
}
