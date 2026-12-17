using Xunit;

namespace focal.Tests
{
    public class Method_id_347Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ValidateCoinsArrayThrowsWhenArrayIsEmpty() { int[] coinsArray = new int[0]; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); }
[Fact] public void ValidateCoinsArrayThrowsWhenNotContainingCoinOne() { int[] coinsArray = new int[] {2, 3, 4}; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); }
[Fact] public void ValidateCoinsArrayThrowsWhenContainingZero() { int[] coinsArray = new int[] {1, 0, 2}; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); }
[Fact] public void ValidateCoinsArrayThrowsWhenContainingNegative() { int[] coinsArray = new int[] {1, -4, 2}; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); }
[Fact] public void ValidateCoinsArrayThrowsWhenContainingDuplicates() { int[] coinsArray = new int[] {1, 2, 2}; Assert.Throws<InvalidOperationException>(() => Method_id_347.ValidateCoinsArray(coinsArray)); }
[Fact] public void ValidateCoinsArraySucceedsWithValidInput() { int[] coinsArray = new int[] {1, 2, 5, 10}; Method_id_347.ValidateCoinsArray(coinsArray); }

    }
}
