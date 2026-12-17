using Xunit;

namespace focal.Tests
{
    public class Method_id_322Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyInputThrowsArgumentException() { double[] input = new double[0]; Assert.Throws<ArgumentException>(() => Method_id_322.Compute(input)); }
[Fact] public void TestSingleElementInputReturnsOne() { double[] input = new double[] { 5.0 }; double[] result = Method_id_322.Compute(input); Assert.Single(result); Assert.Equal(1.0, result[0], 5); }
[Fact] public void TestMultipleIdenticalElementsReturnsEqualProbabilities() { double[] input = new double[] { 1.0, 1.0 }; double[] result = Method_id_322.Compute(input); Assert.Equal(2, result.Length); Assert.Equal(0.5, result[0], 5); Assert.Equal(0.5, result[1], 5); }
[Fact] public void TestZeroInputReturnsEqualProbabilities() { double[] input = new double[] { 0.0, 0.0, 0.0, 0.0 }; double[] result = Method_id_322.Compute(input); Assert.Equal(4, result.Length); Assert.Equal(0.25, result[0], 5); Assert.Equal(0.25, result[1], 5); Assert.Equal(0.25, result[2], 5); Assert.Equal(0.25, result[3], 5); }
[Fact] public void TestNegativeElementsReturnsCorrectProbabilities() { double[] input = new double[] { -1.0, -1.0 }; double[] result = Method_id_322.Compute(input); Assert.Equal(2, result.Length); Assert.Equal(0.5, result[0], 5); Assert.Equal(0.5, result[1], 5); }

    }
}
