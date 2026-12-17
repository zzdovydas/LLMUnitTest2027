using Xunit;

namespace focal.Tests
{
    public class Method_id_272Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ShiftPatternAfterBadCharacterIgnoreCaseFalseReturnsMaxDifference() { string text = "hello"; int shift = 1; int index = 2; int[] badCharacterTable = new int[256]; badCharacterTable['l'] = 0; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(3, result); }
[Fact] public void ShiftPatternAfterBadCharacterIgnoreCaseTrueReturnsMaxDifference() { string text = "hello"; int shift = 0; int index = 3; int[] badCharacterTable = new int[256]; badCharacterTable['L'] = 1; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, true); Assert.Equal(2, result); }
[Fact] public void ShiftPatternAfterBadCharacterMaxReturnsOneWhenDifferenceIsNegative() { string text = "hello"; int shift = 1; int index = 2; int[] badCharacterTable = new int[256]; badCharacterTable['l'] = 5; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(2, result); }
[Fact] public void ShiftPatternAfterBadCharacterMaxReturnsOneWhenDifferenceIsExactlyOne() { string text = "hello"; int shift = 0; int index = 4; int[] badCharacterTable = new int[256]; badCharacterTable['o'] = 3; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(1, result); }
[Fact] public void ShiftPatternAfterBadCharacterThrowsIndexOutOfRangeExceptionWhenOutOfBounds() { string text = "a"; int shift = 1; int index = 1; int[] badCharacterTable = new int[256]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false)); }

    }
}
