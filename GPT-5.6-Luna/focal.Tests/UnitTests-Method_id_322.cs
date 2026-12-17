using Xunit;

namespace focal.Tests
{
    public class Method_id_322Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNullInputThrowsNullReferenceException()
{
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_322.Compute(null));

    Assert.NotNull(exception);
}
[Fact]
public void TestEmptyInputThrowsArgumentException()
{
    var input = new double[] { };

    var exception = Assert.Throws<System.ArgumentException>(() => Method_id_322.Compute(input));

    Assert.Equal("Array is empty.", exception.Message);
}
[Fact]
public void TestSingleInputReturnsOne()
{
    var input = new double[] { 7.25 };

    var result = Method_id_322.Compute(input);

    Assert.Equal(1, result.Length);
    Assert.Equal(1.0, result[0]);
}
[Fact]
public void TestMultipleInputsReturnNormalizedProbabilities()
{
    var input = new double[] { 1.0, 2.0, 3.0 };
    var exponentSum = System.Math.Exp(1.0) + System.Math.Exp(2.0) + System.Math.Exp(3.0);

    var result = Method_id_322.Compute(input);

    Assert.Equal(System.Math.Exp(1.0) / exponentSum, result[0], 12);
    Assert.Equal(System.Math.Exp(2.0) / exponentSum, result[1], 12);
    Assert.Equal(System.Math.Exp(3.0) / exponentSum, result[2], 12);
    Assert.Equal(1.0, result[0] + result[1] + result[2], 12);
}
[Fact]
public void TestNegativeAndZeroInputsReturnValidProbabilities()
{
    var input = new double[] { -2.0, 0.0, 2.0 };
    var exponentSum = System.Math.Exp(-2.0) + System.Math.Exp(0.0) + System.Math.Exp(2.0);

    var result = Method_id_322.Compute(input);

    Assert.Equal(System.Math.Exp(-2.0) / exponentSum, result[0], 12);
    Assert.Equal(1.0 / exponentSum, result[1], 12);
    Assert.Equal(System.Math.Exp(2.0) / exponentSum, result[2], 12);
    Assert.True(result[0] < result[1]);
    Assert.True(result[1] < result[2]);
}
[Fact]
public void TestLargeFiniteInputsRemainNormalized()
{
    var input = new double[] { 700.0, 699.0 };
    var firstExponent = System.Math.Exp(700.0);
    var secondExponent = System.Math.Exp(699.0);
    var exponentSum = firstExponent + secondExponent;

    var result = Method_id_322.Compute(input);

    Assert.Equal(firstExponent / exponentSum, result[0], 12);
    Assert.Equal(secondExponent / exponentSum, result[1], 12);
    Assert.Equal(1.0, result[0] + result[1], 12);
}
[Fact]
public void TestNaNInputProducesNaNProbabilities()
{
    var input = new double[] { System.Double.NaN, 1.0 };

    var result = Method_id_322.Compute(input);

    Assert.True(System.Double.IsNaN(result[0]));
    Assert.True(System.Double.IsNaN(result[1]));
}
[Fact]
public void TestPositiveInfinityInputProducesExpectedFloatingPointResults()
{
    var input = new double[] { System.Double.PositiveInfinity, 0.0 };

    var result = Method_id_322.Compute(input);

    Assert.True(System.Double.IsNaN(result[0]));
    Assert.Equal(0.0, result[1]);
}
[Fact]
public void TestNegativeInfinityInputProducesZeroAndOne()
{
    var input = new double[] { System.Double.NegativeInfinity, 0.0 };

    var result = Method_id_322.Compute(input);

    Assert.Equal(0.0, result[0]);
    Assert.Equal(1.0, result[1]);
}

    }
}
