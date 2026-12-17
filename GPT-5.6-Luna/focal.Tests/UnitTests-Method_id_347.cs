using Xunit;

namespace focal.Tests
{
    public class Method_id_347Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestNullCoinsArrayThrowsArgumentNullException() { var exception = Assert.Throws<ArgumentNullException>(() => Method_id_347.ValidateCoinsArray(null)); Assert.Equal("Value cannot be null. (Parameter 'source')", exception.Message); }
[Fact] void TestEmptyCoinsArrayThrowsInvalidOperationException() { var coinsArray = Array.Empty<int>(); var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Equal("Coins array cannot be empty coinsAsArray.", exception.Message); }
[Fact] void TestCoinsArrayWithoutOneThrowsInvalidOperationException() { var coinsArray = new[] { 2, 3, 5 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Equal("Coins array must contain coin 1 coinsAsArray.", exception.Message); }
[Fact] void TestCoinsArrayWithZeroThrowsInvalidOperationException() { var coinsArray = new[] { 1, 0 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Equal("coinsAsArray cannot contain numbers less than or equal to zero", exception.Message); }
[Fact] void TestCoinsArrayWithNegativeValueThrowsInvalidOperationException() { var coinsArray = new[] { 1, -1 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Equal("coinsAsArray cannot contain numbers less than or equal to zero", exception.Message); }
[Fact] void TestCoinsArrayWithDuplicateValuesThrowsInvalidOperationException() { var coinsArray = new[] { 1, 2, 2 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Equal("Coins array cannot contain duplicates coinsAsArray.", exception.Message); }
[Fact] void TestCoinsArrayWithDuplicateOneThrowsInvalidOperationException() { var coinsArray = new[] { 1, 1 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Equal("Coins array cannot contain duplicates coinsAsArray.", exception.Message); }
[Fact] void TestValidSingleCoinArrayDoesNotThrow() { var coinsArray = new[] { 1 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Null(exception); }
[Fact] void TestValidUniquePositiveCoinsArrayDoesNotThrow() { var coinsArray = new[] { 1, 2, 5, 10 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Null(exception); }

    }
}
