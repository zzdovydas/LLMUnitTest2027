using Xunit;

namespace focal.Tests
{
    public class Method_id_503Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindPrimesUpTo_WithInclusiveUpperBoundLessThan2_ReturnsArrayWithFalseOnlyAfterOne() { var instance = new Method_id_503(); int bound = 1; var result = instance.FindPrimesUpTo(bound); Assert.Equal(new bool[] { false, false }, result); }
[Fact] public void FindPrimesUpTo_WithInclusiveUpperBoundOf2_ReturnsCorrectPrimeValues() { var instance = new Method_id_503(); int bound = 2; var result = instance.FindPrimesUpTo(bound); Assert.Equal(new bool[] { false, false, true }, result); }
[Fact] public void FindPrimesUpTo_WithUpperBound10_ReturnsCorrectPrimeFlags() { var instance = new Method_id_503(); int bound = 10; var result = instance.FindPrimesUpTo(bound); Assert.Equal(new bool[] { false, false, true, true, false, true, false, true, false, false, false }, result); }
[Fact] public void FindPrimesUpTo_WithLargeUpperBoundOnlyReturnsPrimeFlags() { var instance = new Method_id_503(); int bound = 20; var result = instance.FindPrimesUpTo(bound); Assert.True(result[2]); Assert.True(result[3]); Assert.False(result[4]); Assert.True(result[5]); Assert.False(result[6]); Assert.True(result[7]); Assert.False(result[8]); Assert.False(result[9]); Assert.False(result[10]); Assert.True(result[11]); Assert.False(result[12]); Assert.True(result[13]); Assert.False(result[14]); Assert.False(result[15]); Assert.False(result[16]); Assert.True(result[17]); Assert.False(result[18]); Assert.True(result[19]); Assert.False(result[20]); }

    }
}
