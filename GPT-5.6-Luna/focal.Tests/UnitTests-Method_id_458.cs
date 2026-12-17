using Xunit;

namespace focal.Tests
{
    public class Method_id_458Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestAllPositiveValuesReturnsExpectedFractions()
{
    var sut = new Method_id_458();
    var values = new[] { 1, 2, int.MaxValue, 4 };
    var expected = new[]
    {
        ((decimal)4 / 4).ToString("N6"),
        ((decimal)0 / 4).ToString("N6"),
        ((decimal)0 / 4).ToString("N6")
    };

    var actual = sut.CountFractions(4, values);

    Assert.Equal(expected, actual);
}
[Fact]
void TestAllNegativeValuesReturnsExpectedFractions()
{
    var sut = new Method_id_458();
    var values = new[] { -1, -2, int.MinValue, -4 };
    var expected = new[]
    {
        ((decimal)0 / 4).ToString("N6"),
        ((decimal)4 / 4).ToString("N6"),
        ((decimal)0 / 4).ToString("N6")
    };

    var actual = sut.CountFractions(4, values);

    Assert.Equal(expected, actual);
}
[Fact]
void TestAllZeroValuesReturnsExpectedFractions()
{
    var sut = new Method_id_458();
    var values = new[] { 0, 0, 0, 0 };
    var expected = new[]
    {
        ((decimal)0 / 4).ToString("N6"),
        ((decimal)0 / 4).ToString("N6"),
        ((decimal)4 / 4).ToString("N6")
    };

    var actual = sut.CountFractions(4, values);

    Assert.Equal(expected, actual);
}
[Fact]
void TestMixedValuesReturnsSixDecimalFractions()
{
    var sut = new Method_id_458();
    var values = new[] { -1, 0, 1, int.MinValue, int.MaxValue, 0 };
    var expected = new[]
    {
        ((decimal)2 / 6).ToString("N6"),
        ((decimal)2 / 6).ToString("N6"),
        ((decimal)2 / 6).ToString("N6")
    };

    var actual = sut.CountFractions(6, values);

    Assert.Equal(expected, actual);
}
[Fact]
void TestLengthUsesOnlyRequestedElements()
{
    var sut = new Method_id_458();
    var values = new[] { -1, 0, 1, 999 };
    var expected = new[]
    {
        ((decimal)1 / 2).ToString("N6"),
        ((decimal)1 / 2).ToString("N6"),
        ((decimal)0 / 2).ToString("N6")
    };

    var actual = sut.CountFractions(2, values);

    Assert.Equal(expected, actual);
}
[Fact]
void TestNegativeLengthReturnsZeroFractions()
{
    var sut = new Method_id_458();
    var values = new int[0];
    var expected = new[]
    {
        ((decimal)0 / -1).ToString("N6"),
        ((decimal)0 / -1).ToString("N6"),
        ((decimal)0 / -1).ToString("N6")
    };

    var actual = sut.CountFractions(-1, values);

    Assert.Equal(expected, actual);
}
[Fact]
void TestZeroLengthThrowsDivideByZeroException()
{
    var sut = new Method_id_458();
    var values = new int[0];

    var exception = Assert.Throws<System.DivideByZeroException>(() => sut.CountFractions(0, values));

    Assert.NotNull(exception);
}
[Fact]
void TestNullArrayThrowsNullReferenceException()
{
    var sut = new Method_id_458();

    var exception = Assert.Throws<System.NullReferenceException>(() => sut.CountFractions(1, null));

    Assert.NotNull(exception);
}
[Fact]
void TestLengthGreaterThanArrayThrowsIndexOutOfRangeException()
{
    var sut = new Method_id_458();
    var values = new[] { 1, 2 };

    var exception = Assert.Throws<System.IndexOutOfRangeException>(() => sut.CountFractions(3, values));

    Assert.NotNull(exception);
}

    }
}
