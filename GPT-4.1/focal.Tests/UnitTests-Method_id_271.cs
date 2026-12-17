using Xunit;

namespace focal.Tests
{
    public class Method_id_271Tests
    {
        // Generated tests will be inserted below.
        [Theory] 
[InlineData("abcdef", 0, 2, 6, false, 'c', 2, 1)]
[InlineData("abcdef", 1, 2, 6, false, 'd', 2, 1)]
[InlineData("aBcdef", 1, 2, 6, true, 'D', 2, 1)]
[InlineData("abcdef", 3, 2, 6, false, 'f', 0, 2)]
[InlineData("abcdef", 4, 2, 6, false, ' ', 0, 1)]
public void TestShiftPatternToNextCharacterWithLastOccurrenceOfPattern_Branches(string text, int shift, int wordLength, int textLength, bool ignoreCase, char testChar, int tableValue, int expected)
{
    var badCharacterTable = new int[128];
    for (int i = 0; i < badCharacterTable.Length; i++) badCharacterTable[i] = 0;
    badCharacterTable[ignoreCase ? char.ToUpperInvariant(testChar) : testChar] = tableValue;
    var span = new Span<int>(badCharacterTable);
    int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, shift, wordLength, textLength, span, ignoreCase);
    if (shift + wordLength < textLength)
    {
        Assert.Equal(shift + (wordLength - tableValue), result);
    }
    else
    {
        Assert.Equal(shift + 1, result);
    }
}
[Fact] public void TestShiftPatternToNextCharacterWithLastOccurrenceOfPattern_AtEndOfTextReturnsOne() { var badCharacterTable = new int[128]; var span = new Span<int>(badCharacterTable); int shift = 5; int wordLength = 1; int textLength = 6; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern("abcdef", shift, wordLength, textLength, span, false); Assert.Equal(shift + 1, result); }
[Fact] public void TestShiftPatternToNextCharacterWithLastOccurrenceOfPattern_IgnoreCaseTrueHandlesUpperCase() { var badCharacterTable = new int[128]; char c = char.ToUpperInvariant('e'); badCharacterTable[c] = 3; var span = new Span<int>(badCharacterTable); int shift = 0, wordLength = 4, textLength = 6; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern("abcdEf", shift, wordLength, textLength, span, true); Assert.Equal(shift + (wordLength - 3), result); }

    }
}
