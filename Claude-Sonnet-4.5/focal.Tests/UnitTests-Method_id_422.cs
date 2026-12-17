using Xunit;

namespace focal.Tests
{
    public class Method_id_422Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothFalseShouldReturnA() { char result = Method_id_422.BitsToChar(false, false); Assert.Equal('A', result); }
[Fact] internal void TestFirstFalseSecondTrueShouldReturnT() { char result = Method_id_422.BitsToChar(false, true); Assert.Equal('T', result); }
[Fact] internal void TestFirstTrueSecondFalseShouldReturnG() { char result = Method_id_422.BitsToChar(true, false); Assert.Equal('G', result); }
[Fact] internal void TestBothTrueShouldReturnC() { char result = Method_id_422.BitsToChar(true, true); Assert.Equal('C', result); }

    }
}
