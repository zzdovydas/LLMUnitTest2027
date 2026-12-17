using Xunit;

namespace focal.Tests
{
    public class Method_id_322Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ComputeWithEmptyInputThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_322.Compute(new double[0])); }
[Fact] public void ComputeWithSingleElementReturnsOne() { var input = new double[] { 2.0 }; var result = Method_id_322.Compute(input); Assert.Single(result); Assert.Equal(1.0, result[0], 10); }
[Fact] public void ComputeWithMultipleDistinctElementsSumsToOne() { var input = new double[] { 1.0, 2.0, 3.0 }; var result = Method_id_322.Compute(input); Assert.Equal(3, result.Length); Assert.True(result.All(r => r > 0 && r < 1)); Assert.Equal(1.0, result.Sum(), 10); }
[Fact] public void ComputeWithAllZerosReturnsUniformDistribution() { var input = new double[] { 0.0, 0.0, 0.0, 0.0 }; var result = Method_id_322.Compute(input); foreach (var value in result) { Assert.Equal(0.25, value, 10); } Assert.Equal(1.0, result.Sum(), 10); }
[Fact] public void ComputeWithNegativeAndPositiveNumbers() { var input = new double[] { -1.0, 0.0, 1.0 }; var result = Method_id_322.Compute(input); Assert.Equal(3, result.Length); Assert.True(result.All(r => r > 0 && r < 1)); Assert.Equal(1.0, result.Sum(), 10); }

    }
}
