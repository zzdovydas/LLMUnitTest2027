using Xunit;

namespace focal.Tests
{
    public class Method_id_443Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void TestPositiveNumberReversesCorrectly(){int x = 123;int expected = 321;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestPositiveNumberEndingWithZeroReversesCorrectly(){int x = 120;int expected = 21;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestSingleDigitPositiveNumberReversesCorrectly(){int x = 7;int expected = 7;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestZeroReturnsZero(){int x = 0;int expected = 0;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestNegativeNumberReversesCorrectly(){int x = -123;int expected = -321;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestNegativeNumberEndingWithZeroReversesCorrectly(){int x = -120;int expected = -21;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestSingleDigitNegativeNumberReversesCorrectly(){int x = -7;int expected = -7;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}
[Fact]public void TestNegativeNumberTriggeringPopLessThanMinIntMod10(){int x = -19;int expected = 0;int actual = Method_id_443.Reverse(x);Assert.Equal(expected, actual);}

    }
}
