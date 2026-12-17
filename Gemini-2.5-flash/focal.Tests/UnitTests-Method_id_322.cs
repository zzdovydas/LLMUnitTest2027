using Xunit;

namespace focal.Tests
{
    public class Method_id_322Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ComputeThrowsArgumentExceptionForEmptyInput() { Assert.Throws<ArgumentException>(() => Method_id_322.Compute(new double[0])); }
[Fact] public void ComputeSingleElementInputReturnsOne() { double[] input = { 0.0 }; double[] expected = { 1.0 }; double[] actual = Method_id_322.Compute(input); Assert.Equal(expected.Length, actual.Length); for (int i = 0; i < expected.Length; i++) { Assert.Equal(expected[i], actual[i], 8); } }
[Fact] public void ComputeMultipleElementsReturnsCorrectProbabilities() { double[] input = { 1.0, 2.0, 3.0 }; double exp1 = Math.Exp(1.0); double exp2 = Math.Exp(2.0); double exp3 = Math.Exp(3.0); double sum = exp1 + exp2 + exp3; double[] expected = { exp1 / sum, exp2 / sum, exp3 / sum }; double[] actual = Method_id_322.Compute(input); Assert.Equal(expected.Length, actual.Length); for (int i = 0; i < expected.Length; i++) { Assert.Equal(expected[i], actual[i], 8); } }
[Fact] public void ComputeAllSameElementsReturnsEvenDistribution() { double[] input = { 0.0, 0.0, 0.0 }; double expectedValue = 1.0 / 3.0; double[] expected = { expectedValue, expectedValue, expectedValue }; double[] actual = Method_id_322.Compute(input); Assert.Equal(expected.Length, actual.Length); for (int i = 0; i < expected.Length; i++) { Assert.Equal(expected[i], actual[i], 8); } }
[Fact] public void ComputeNegativeElementsReturnsCorrectProbabilities() { double[] input = { -1.0, -2.0 }; double expNeg1 = Math.Exp(-1.0); double expNeg2 = Math.Exp(-2.0); double sum = expNeg1 + expNeg2; double[] expected = { expNeg1 / sum, expNeg2 / sum }; double[] actual = Method_id_322.Compute(input); Assert.Equal(expected.Length, actual.Length); for (int i = 0; i < expected.Length; i++) { Assert.Equal(expected[i], actual[i], 8); } }
[Fact] public void ComputeMixedElementsReturnsCorrectProbabilities() { double[] input = { -1.0, 0.0, 1.0 }; double expNeg1 = Math.Exp(-1.0); double exp0 = Math.Exp(0.0); double exp1 = Math.Exp(1.0); double sum = expNeg1 + exp0 + exp1; double[] expected = { expNeg1 / sum, exp0 / sum, exp1 / sum }; double[] actual = Method_id_322.Compute(input); Assert.Equal(expected.Length, actual.Length); for (int i = 0; i < expected.Length; i++) { Assert.Equal(expected[i], actual[i], 8); } }
[Fact] public void ComputeAllNegativeInfinityReturnsNaN() { double[] input = { double.NegativeInfinity, double.NegativeInfinity }; double[] actual = Method_id_322.Compute(input); Assert.Equal(input.Length, actual.Length); Assert.True(double.IsNaN(actual[0])); Assert.True(double.IsNaN(actual[1])); }
[Fact] public void ComputeOneNegativeInfinityOthersNormalReturnsExpected() { double[] input = { 0.0, double.NegativeInfinity }; double[] expected = { 1.0, 0.0 }; double[] actual = Method_id_322.Compute(input); Assert.Equal(expected.Length, actual.Length); for (int i = 0; i < expected.Length; i++) { Assert.Equal(expected[i], actual[i], 8); } }
[Fact] public void ComputeOnePositiveInfinityOthersNormalReturnsExpected() { double[] input = { 0.0, 1.0, double.PositiveInfinity }; double[] actual = Method_id_322.Compute(input); Assert.Equal(input.Length, actual.Length); Assert.Equal(0.0, actual[0], 8); Assert.Equal(0.0, actual[1], 8); Assert.True(double.IsNaN(actual[2])); }
[Fact] public void ComputeAllPositiveInfinityReturnsNaN() { double[] input = { double.PositiveInfinity, double.PositiveInfinity }; double[] actual = Method_id_322.Compute(input); Assert.Equal(input.Length, actual.Length); Assert.True(double.IsNaN(actual[0])); Assert.True(double.IsNaN(actual[1])); }
[Fact] public void ComputeOneNaNInputReturnsNaN() { double[] input = { 0.0, double.NaN }; double[] actual = Method_id_322.Compute(input); Assert.Equal(input.Length, actual.Length); Assert.True(double.IsNaN(actual[0])); Assert.True(double.IsNaN(actual[1])); }

    }
}
