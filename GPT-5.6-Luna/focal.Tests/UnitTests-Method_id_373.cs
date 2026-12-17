using Xunit;

namespace focal.Tests
{
    public class Method_id_373Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullSourceNumberReturnsEmpty()
{
    var sourceNumber = (string)null;
    var sourceBaseChars = (string)null;
    var destinationBaseChars = (string)null;

    var result = Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars);

    Assert.Equal(string.Empty, result);
}
[Fact] public void TestEmptySourceNumberReturnsEmpty()
{
    var sourceNumber = string.Empty;
    var sourceBaseChars = string.Empty;
    var destinationBaseChars = string.Empty;

    var result = Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars);

    Assert.Equal(string.Empty, result);
}
[Fact] public void TestSourceBaseLengthZeroThrowsException()
{
    var sourceNumber = "1";
    var sourceBaseChars = string.Empty;
    var destinationBaseChars = "01";

    var exception = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars));

    Assert.Equal("Invalid source base length.", exception.Message);
}
[Fact] public void TestSourceBaseLengthOneThrowsException()
{
    var sourceNumber = "0";
    var sourceBaseChars = "0";
    var destinationBaseChars = "01";

    var exception = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars));

    Assert.Equal("Invalid source base length.", exception.Message);
}
[Fact] public void TestDestinationBaseLengthZeroThrowsException()
{
    var sourceNumber = "1";
    var sourceBaseChars = "01";
    var destinationBaseChars = string.Empty;

    var exception = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars));

    Assert.Equal("Invalid destination base length.", exception.Message);
}
[Fact] public void TestDestinationBaseLengthOneThrowsException()
{
    var sourceNumber = "1";
    var sourceBaseChars = "01";
    var destinationBaseChars = "0";

    var exception = Assert.Throws<Exception>(() => Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars));

    Assert.Equal("Invalid destination base length.", exception.Message);
}
[Fact] public void TestZeroValueReturnsEmpty()
{
    var sourceNumber = "0";
    var sourceBaseChars = "01";
    var destinationBaseChars = "0123456789";

    var result = Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars);

    Assert.Equal(string.Empty, result);
}
[Fact] public void TestBinaryNumberConvertsToDecimal()
{
    var sourceNumber = "1010";
    var sourceBaseChars = "01";
    var destinationBaseChars = "0123456789";

    var result = Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars);

    Assert.Equal("10", result);
}
[Fact] public void TestHexadecimalNumberConvertsToBinary()
{
    var sourceNumber = "FF";
    var sourceBaseChars = "0123456789ABCDEF";
    var destinationBaseChars = "01";

    var result = Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars);

    Assert.Equal("11111111", result);
}
[Fact] public void TestNullSourceBaseCharactersThrowsNullReferenceException()
{
    var sourceNumber = "1";
    var sourceBaseChars = (string)null;
    var destinationBaseChars = "01";

    var exception = Assert.Throws<NullReferenceException>(() => Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars));

    Assert.NotNull(exception);
}
[Fact] public void TestNullDestinationBaseCharactersThrowsNullReferenceException()
{
    var sourceNumber = "1";
    var sourceBaseChars = "01";
    var destinationBaseChars = (string)null;

    var exception = Assert.Throws<NullReferenceException>(() => Method_id_373.ConvertWhole(sourceNumber, sourceBaseChars, destinationBaseChars));

    Assert.NotNull(exception);
}

    }
}
