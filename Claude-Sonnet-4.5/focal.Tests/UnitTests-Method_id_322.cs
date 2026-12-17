using Xunit;

namespace focal.Tests
{
    public class Method_id_322Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_322.Compute(new double[0])); Assert.Equal("Array is empty.", exception.Message); }
[Fact] internal void TestSingleElementArrayReturnsOne() { var input = new double[] { 5.0 }; var result = Method_id_322.Compute(input); Assert.Single(result); Assert.Equal(1.0, result[0], 10); }
[Fact] internal void TestTwoElementsArrayReturnsProbabilities() { var input = new double[] { 1.0, 2.0 }; var result = Method_id_322.Compute(input); Assert.Equal(2, result.Length); Assert.True(result[0] > 0 && result[0] < 1); Assert.True(result[1] > 0 && result[1] < 1); Assert.Equal(1.0, result[0] + result[1], 10); }
[Fact] internal void TestMultipleElementsArraySumsToOne() { var input = new double[] { 1.0, 2.0, 3.0, 4.0 }; var result = Method_id_322.Compute(input); Assert.Equal(4, result.Length); var sum = result.Sum(); Assert.Equal(1.0, sum, 10); }
[Fact] internal void TestAllZerosReturnsEqualProbabilities() { var input = new double[] { 0.0, 0.0, 0.0 }; var result = Method_id_322.Compute(input); Assert.Equal(3, result.Length); Assert.Equal(1.0 / 3.0, result[0], 10); Assert.Equal(1.0 / 3.0, result[1], 10); Assert.Equal(1.0 / 3.0, result[2], 10); }
[Fact] internal void TestNegativeValuesReturnsProbabilities() { var input = new double[] { -1.0, -2.0, -3.0 }; var result = Method_id_322.Compute(input); Assert.Equal(3, result.Length); var sum = result.Sum(); Assert.Equal(1.0, sum, 10); Assert.True(result[0] > result[1]); Assert.True(result[1] > result[2]); }
[Fact] internal void TestMixedValuesReturnsProbabilities() { var input = new double[] { -1.0, 0.0, 1.0 }; var result = Method_id_322.Compute(input); Assert.Equal(3, result.Length); var sum = result.Sum(); Assert.Equal(1.0, sum, 10); Assert.True(result[2] > result[1]); Assert.True(result[1] > result[0]); }
[Fact] internal void TestLargeValuesReturnsProbabilities() { var input = new double[] { 100.0, 200.0 }; var result = Method_id_322.Compute(input); Assert.Equal(2, result.Length); Assert.True(result[0] >= 0 && result[0] <= 1); Assert.True(result[1] >= 0 && result[1] <= 1); Assert.Equal(1.0, result[0] + result[1], 10); Assert.True(result[1] > result[0]); }
[Fact] internal void TestIdenticalValuesReturnsEqualProbabilities() { var input = new double[] { 5.0, 5.0, 5.0, 5.0 }; var result = Method_id_322.Compute(input); Assert.Equal(4, result.Length); Assert.Equal(0.25, result[0], 10); Assert.Equal(0.25, result[1], 10); Assert.Equal(0.25, result[2], 10); Assert.Equal(0.25, result[3], 10); }

    }
}
