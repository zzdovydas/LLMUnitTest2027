using Xunit;

namespace focal.Tests
{
    public class Method_id_271Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestShiftPlusWordLengthLessThanTextLengthAndIgnoreCaseFalse()
{
    string text = "abcde";
    int shift = 0;
    int wordLength = 2;
    int textLength = 5;
    int[] table = new int[65536];
    table['c'] = 1;
    Span<int> badCharacterTable = table;

    int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, shift, wordLength, textLength, badCharacterTable, false);

    Assert.Equal(1, result);
}
[Fact]
public void TestShiftPlusWordLengthLessThanTextLengthAndIgnoreCaseTrue()
{
    string text = "abcde";
    int shift = 1;
    int wordLength = 2;
    int textLength = 5;
    int[] table = new int[65536];
    table['D'] = 2;
    Span<int> badCharacterTable = table;

    int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, shift, wordLength, textLength, badCharacterTable, true);

    Assert.Equal(1, result);
}
[Fact]
public void TestShiftPlusWordLengthGreaterThanOrEqualTextLength()
{
    string text = "abcde";
    int shift = 3;
    int wordLength = 2;
    int textLength = 5;
    int[] table = new int[65536];
    Span<int> badCharacterTable = table;

    int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, shift, wordLength, textLength, badCharacterTable, false);

    Assert.Equal(4, result);
}

    }
}
