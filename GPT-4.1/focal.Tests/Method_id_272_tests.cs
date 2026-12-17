using Xunit;

namespace focal.Tests
{
    public class Method_id_272Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ShiftPatternAfterBadCharacterWithIgnoreCaseFalseReturnsExpectedShift() { string text = "abcXYZ"; int shift = 1; int index = 2; int[] badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['c'] = 1; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(3, result); }
[Fact] public void ShiftPatternAfterBadCharacterWithIgnoreCaseTrueHandlesUpperCase() { string text = "aBcXyZ"; int shift = 0; int index = 1; int[] badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['B'] = 0; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, true); Assert.Equal(2, result); }
[Fact] public void ShiftPatternAfterBadCharacterUsesMaxWithOne() { string text = "abcdef"; int shift = 1; int index = 0; int[] badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['b'] = 10; int result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(2, result); }
[Fact] public void ShiftPatternAfterBadCharacterThrowsIndexOutOfRangeWhenTextTooShort() { string text = "ab"; int shift = 1; int index = 2; int[] badCharacterTable = new int[char.MaxValue + 1]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false)); }
[Fact] public void ShiftPatternAfterBadCharacterThrowsArgumentNullExceptionWhenTextIsNull() { int[] badCharacterTable = new int[char.MaxValue + 1]; Assert.Throws<ArgumentNullException>(() => Method_id_272.ShiftPatternAfterBadCharacter(null, 0, 0, badCharacterTable, false)); }

    }
}
