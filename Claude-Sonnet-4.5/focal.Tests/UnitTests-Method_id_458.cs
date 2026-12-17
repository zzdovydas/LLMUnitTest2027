using Xunit;

namespace focal.Tests
{
    public class Method_id_458Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestAllPositiveNumbers() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 1, 2, 3, 4, 5 }; string[] result = method.CountFractions(5, A); Assert.Equal("1.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] internal void TestAllNegativeNumbers() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { -1, -2, -3, -4, -5 }; string[] result = method.CountFractions(5, A); Assert.Equal("0.000000", result[0]); Assert.Equal("1.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] internal void TestAllZeroes() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 0, 0, 0, 0, 0 }; string[] result = method.CountFractions(5, A); Assert.Equal("0.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("1.000000", result[2]); }
[Fact] internal void TestMixedNumbers() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { -1, 0, 1, 2, -2 }; string[] result = method.CountFractions(5, A); Assert.Equal("0.400000", result[0]); Assert.Equal("0.400000", result[1]); Assert.Equal("0.200000", result[2]); }
[Fact] internal void TestSinglePositiveNumber() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 5 }; string[] result = method.CountFractions(1, A); Assert.Equal("1.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] internal void TestSingleNegativeNumber() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { -5 }; string[] result = method.CountFractions(1, A); Assert.Equal("0.000000", result[0]); Assert.Equal("1.000000", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] internal void TestSingleZero() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 0 }; string[] result = method.CountFractions(1, A); Assert.Equal("0.000000", result[0]); Assert.Equal("0.000000", result[1]); Assert.Equal("1.000000", result[2]); }
[Fact] internal void TestTwoPositivesOneNegative() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 1, 2, -1 }; string[] result = method.CountFractions(3, A); Assert.Equal("0.666667", result[0]); Assert.Equal("0.333333", result[1]); Assert.Equal("0.000000", result[2]); }
[Fact] internal void TestEqualDistribution() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 1, -1, 0 }; string[] result = method.CountFractions(3, A); Assert.Equal("0.333333", result[0]); Assert.Equal("0.333333", result[1]); Assert.Equal("0.333333", result[2]); }
[Fact] internal void TestLargeArrayWithMixedValues() { Method_id_458 method = new Method_id_458(); int[] A = new int[] { 1, 2, 3, 4, 5, -1, -2, -3, 0, 0 }; string[] result = method.CountFractions(10, A); Assert.Equal("0.500000", result[0]); Assert.Equal("0.300000", result[1]); Assert.Equal("0.200000", result[2]); }

    }
}
