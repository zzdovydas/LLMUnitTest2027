using Xunit;

namespace focal.Tests
{
    public class Method_id_347Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayThrowsInvalidOperationException() { var coins = new int[0]; var ex = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Contains("cannot be empty", ex.Message); }
[Fact] public void TestArrayWithoutOneThrowsInvalidOperationException() { var coins = new int[] { 2, 5, 10 }; var ex = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Contains("must contain coin 1", ex.Message); }
[Fact] public void TestArrayWithNegativeNumberThrowsInvalidOperationException() { var coins = new int[] { 1, -2, 5 }; var ex = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Contains("cannot contain numbers less than or equal to zero", ex.Message); }
[Fact] public void TestArrayWithZeroThrowsInvalidOperationException() { var coins = new int[] { 1, 0, 5 }; var ex = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Contains("cannot contain numbers less than or equal to zero", ex.Message); }
[Fact] public void TestArrayWithDuplicatesThrowsInvalidOperationException() { var coins = new int[] { 1, 2, 2, 5 }; var ex = Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Contains("cannot contain duplicates", ex.Message); }
[Fact] public void TestArrayWithDuplicateOnesThrowsInvalidOperationException() { var coins = new int[] { 1, 1 }; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); }
[Fact] public void TestValidArrayDoesNotThrow() { var coins = new int[] { 1, 5, 10, 25 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Null(exception); }
[Fact] public void TestSingleCoinOneDoesNotThrow() { var coins = new int[] { 1 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Null(exception); }
[Fact] public void TestNullArrayThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_347.ValidateCoinsArray(null)); }

    }
}
