using Xunit;

namespace focal.Tests
{
    public class Method_id_322Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayThrowsArgumentException() { var input = new double[0]; var ex = Assert.Throws<ArgumentException>(() => Method_id_322.Compute(input)); Assert.Equal("Array is empty.", ex.Message); }
[Fact] public void TestSingleElementReturnsOne() { var input = new double[] { 5.0 }; var result = Method_id_322.Compute(input); Assert.Single(result); Assert.Equal(1.0, result[0], 10); }
[Fact] public void TestEqualElementsReturnsUniformDistribution() { var input = new double[] { 1.0, 1.0, 1.0, 1.0 }; var result = Method_id_322.Compute(input); Assert.Equal(4, result.Length); foreach (var value in result) { Assert.Equal(0.25, value, 10); } }
[Fact] public void TestKnownValuesReturnsExpectedProbabilities() { var input = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_322.Compute(input); Assert.Equal(3, result.Length); Assert.Equal(0.0900305732, result[0], 8); Assert.Equal(0.2447284711, result[1], 8); Assert.Equal(0.6652409558, result[2], 8); }
[Fact] public void TestOutputSumsToOne() { var input = new double[] { -1.0, 0.5, 2.5, 3.0, -4.2 }; var result = Method_id_322.Compute(input); Assert.Equal(1.0, result.Sum(), 10); }
[Fact] public void TestNegativeValuesReturnsPositiveProbabilities() { var input = new double[] { -1.0, -2.0, -3.0 }; var result = Method_id_322.Compute(input); Assert.All(result, v => Assert.True(v > 0.0 && v < 1.0)); Assert.True(result[0] > result[1]); Assert.True(result[1] > result[2]); Assert.Equal(1.0, result.Sum(), 10); }
[Fact] public void TestZerosReturnsUniformDistribution() { var input = new double[] { 0.0, 0.0 }; var result = Method_id_322.Compute(input); Assert.Equal(0.5, result[0], 10); Assert.Equal(0.5, result[1], 10); }
[Fact] public void TestDoesNotModifyInputArray() { var input = new double[] { 1.0, 2.0, 3.0 }; var copy = (double[])input.Clone(); var result = Method_id_322.Compute(input); Assert.Equal(copy, input); Assert.NotSame(input, result); }
[Fact] public void TestLargeValuesOverflowReturnsNaN() { var input = new double[] { 1000.0, 1000.0 }; var result = Method_id_322.Compute(input); Assert.True(double.IsNaN(result[0])); Assert.True(double.IsNaN(result[1])); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_322.Compute(null)); }

    }
}
