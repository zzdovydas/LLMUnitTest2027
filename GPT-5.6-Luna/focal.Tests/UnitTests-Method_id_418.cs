using Xunit;

namespace focal.Tests
{
    public class Method_id_418Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyRangeReturnsOne()
{
    decimal n = 5m;
    decimal k = 0m;
    decimal modula = 0m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(1m, actual);
}
[Fact]
void TestCalculatesPermutationWithoutModulo()
{
    decimal n = 5m;
    decimal k = 3m;
    decimal modula = 0m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(60m, actual);
}
[Fact]
void TestCalculatesPermutationWhenModulusIsOne()
{
    decimal n = 5m;
    decimal k = 3m;
    decimal modula = 1m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(60m, actual);
}
[Fact]
void TestAppliesModuloWhenModulusExceedsOne()
{
    decimal n = 5m;
    decimal k = 3m;
    decimal modula = 7m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(4m, actual);
}
[Fact]
void TestCalculatesSingleTermWithModulo()
{
    decimal n = 10m;
    decimal k = 1m;
    decimal modula = 6m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(4m, actual);
}
[Fact]
void TestReturnsZeroWhenRangeContainsZero()
{
    decimal n = 3m;
    decimal k = 5m;
    decimal modula = 0m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(0m, actual);
}
[Fact]
void TestHandlesNegativeModulusWithoutModulo()
{
    decimal n = 4m;
    decimal k = 2m;
    decimal modula = -3m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(12m, actual);
}
[Fact]
void TestHandlesFractionalInputs()
{
    decimal n = 5.5m;
    decimal k = 2.5m;
    decimal modula = 0m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(20m, actual);
}
[Fact]
void TestHandlesNegativeValues()
{
    decimal n = -3m;
    decimal k = 2m;
    decimal modula = 0m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(12m, actual);
}
[Fact]
void TestHandlesNegativeResultWithModulo()
{
    decimal n = -3m;
    decimal k = 1m;
    decimal modula = 2m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(-1m, actual);
}
[Fact]
void TestHandlesFractionalModulus()
{
    decimal n = 5m;
    decimal k = 3m;
    decimal modula = 2.5m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(0m, actual);
}
[Fact]
void TestReturnsOneWhenKIsNegative()
{
    decimal n = 3m;
    decimal k = -2m;
    decimal modula = 7m;

    decimal actual = Method_id_418.PartialPermutation(n, k, modula);

    Assert.Equal(1m, actual);
}
[Fact]
void TestThrowsOverflowWhenProductExceedsDecimalRange()
{
    decimal n = decimal.MaxValue;
    decimal k = 2m;
    decimal modula = 0m;
    System.Action action = () => Method_id_418.PartialPermutation(n, k, modula);

    System.OverflowException exception = Assert.Throws<System.OverflowException>(action);

    Assert.NotNull(exception);
}
[Fact]
void TestThrowsOverflowWhenInitialIndexUnderflows()
{
    decimal n = decimal.MinValue;
    decimal k = 1m;
    decimal modula = 0m;
    System.Action action = () => Method_id_418.PartialPermutation(n, k, modula);

    System.OverflowException exception = Assert.Throws<System.OverflowException>(action);

    Assert.NotNull(exception);
}

    }
}
