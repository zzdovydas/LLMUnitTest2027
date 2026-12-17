using Xunit;

namespace focal.Tests
{
    public class Method_id_280Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyStringReturnsZero()
{
    string number = "";
    string expected = "0";

    string actual = Method_id_280.fixZeros(number);

    Assert.Equal(expected, actual);
}
[Fact]
void TestAllZerosReturnsZero()
{
    string number = "00000";
    string expected = "0";

    string actual = Method_id_280.fixZeros(number);

    Assert.Equal(expected, actual);
}
[Fact]
void TestLeadingZerosAreRemoved()
{
    string number = "00012345";
    string expected = "12345";

    string actual = Method_id_280.fixZeros(number);

    Assert.Equal(expected, actual);
}
[Fact]
void TestNumberWithoutLeadingZerosIsUnchanged()
{
    string number = "12345";
    string expected = "12345";

    string actual = Method_id_280.fixZeros(number);

    Assert.Equal(expected, actual);
}
[Fact]
void TestTrailingZerosArePreserved()
{
    string number = "00012000";
    string expected = "12000";

    string actual = Method_id_280.fixZeros(number);

    Assert.Equal(expected, actual);
}
[Fact]
void TestSingleZeroReturnsZero()
{
    string number = "0";
    string expected = "0";

    string actual = Method_id_280.fixZeros(number);

    Assert.Equal(expected, actual);
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    string number = null;

    Assert.Throws<NullReferenceException>(() => Method_id_280.fixZeros(number));
}

    }
}
