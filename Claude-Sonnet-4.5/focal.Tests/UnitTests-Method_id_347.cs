using Xunit;

namespace focal.Tests
{
    public class Method_id_347Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestValidCoinsArrayWithMultipleCoinsDoesNotThrow() { var coinsArray = new int[] { 1, 5, 10, 25 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Null(exception); }
[Fact] internal void TestValidCoinsArrayWithOnlyCoinOneDoesNotThrow() { var coinsArray = new int[] { 1 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Null(exception); }
[Fact] internal void TestEmptyCoinsArrayThrowsInvalidOperationException() { var coinsArray = new int[] { }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("Coins array cannot be empty", exception.Message); }
[Fact] internal void TestCoinsArrayWithoutCoinOneThrowsInvalidOperationException() { var coinsArray = new int[] { 5, 10, 25 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("Coins array must contain coin 1", exception.Message); }
[Fact] internal void TestCoinsArrayWithZeroThrowsInvalidOperationException() { var coinsArray = new int[] { 0, 1, 5 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("cannot contain numbers less than or equal to zero", exception.Message); }
[Fact] internal void TestCoinsArrayWithNegativeValueThrowsInvalidOperationException() { var coinsArray = new int[] { -5, 1, 10 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("cannot contain numbers less than or equal to zero", exception.Message); }
[Fact] internal void TestCoinsArrayWithDuplicatesThrowsInvalidOperationException() { var coinsArray = new int[] { 1, 5, 5, 10 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("Coins array cannot contain duplicates", exception.Message); }
[Fact] internal void TestCoinsArrayWithMultipleDuplicatesThrowsInvalidOperationException() { var coinsArray = new int[] { 1, 1, 5 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("Coins array cannot contain duplicates", exception.Message); }
[Fact] internal void TestCoinsArrayWithDuplicateCoinOneThrowsInvalidOperationException() { var coinsArray = new int[] { 1, 1 }; var exception = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); Assert.Contains("Coins array cannot contain duplicates", exception.Message); }

    }
}
