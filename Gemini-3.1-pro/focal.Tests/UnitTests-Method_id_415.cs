using Xunit;

namespace focal.Tests
{
    public class Method_id_415Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void PrefixFunctionEmptyStringReturnsEmptyArray() { string pattern = ""; int[] result = Method_id_415.PrefixFunction(pattern); Assert.Empty(result); }
[Fact] public void PrefixFunctionSingleCharacterReturnsArrayWithZero() { string pattern = "A"; int[] result = Method_id_415.PrefixFunction(pattern); Assert.Equal(new int[] { 0 }, result); }
[Fact] public void PrefixFunctionRepeatingCharactersReturnsIncrementalArray() { string pattern = "AAA"; int[] result = Method_id_415.PrefixFunction(pattern); Assert.Equal(new int[] { 0, 1, 2 }, result); }
[Fact] public void PrefixFunctionMixedCharactersReturnsCorrectArray() { string pattern = "ABA"; int[] result = Method_id_415.PrefixFunction(pattern); Assert.Equal(new int[] { 0, 0, 1 }, result); }
[Fact] public void PrefixFunctionNullInputThrowsNullReferenceException() { string pattern = null; Assert.Throws<NullReferenceException>(() => Method_id_415.PrefixFunction(pattern)); }

    }
}
