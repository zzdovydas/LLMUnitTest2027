using Xunit;

namespace focal.Tests
{
    public class Method_id_347Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidArrayDoesNotThrow() { int[] coins = new int[] { 1, 5, 10, 25 }; var exception = Record.Exception(() => Method_id_347.ValidateCoinsArray(coins)); Assert.Null(exception); }
[Fact] public void EmptyArrayThrowsInvalidOperationException() { int[] coins = new int[0]; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); }
[Fact] public void ArrayMissingOneThrowsInvalidOperationException() { int[] coins = new int[] { 2, 5, 10 }; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); }
[Fact] public void ArrayWithZeroThrowsInvalidOperationException() { int[] coins = new int[] { 1, 0, 5 }; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); }
[Fact] public void ArrayWithNegativeThrowsInvalidOperationException() { int[] coins = new int[] { 1, -2, 5 }; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); }
[Fact] public void ArrayWithDuplicatesThrowsInvalidOperationException() { int[] coins = new int[] { 1, 5, 5 }; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coins)); }
[Fact] public void NullArrayThrowsArgumentNullException() { int[] coins = null; Assert.Throws<ArgumentNullException>(() => Method_id_347.ValidateCoinsArray(coins)); }

    }
}
