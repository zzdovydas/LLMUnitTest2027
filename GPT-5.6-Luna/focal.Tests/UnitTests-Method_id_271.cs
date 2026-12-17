using Xunit;

namespace focal.Tests
{
    public class Method_id_271Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestUsesOriginalCharacterForShift()
{
    var text = "abcde";
    var badCharacterTable = new int[char.MaxValue + 1];
    badCharacterTable['c'] = 1;

    var result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 0, 2, 5, badCharacterTable, false);

    Assert.Equal(1, result);
}
[Fact]
void TestUsesUpperInvariantCharacterForShift()
{
    var text = "abcde";
    var badCharacterTable = new int[char.MaxValue + 1];
    badCharacterTable['C'] = 1;

    var result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 0, 2, 5, badCharacterTable, true);

    Assert.Equal(1, result);
}
[Fact]
void TestReturnsSingleStepAtTextBoundary()
{
    var text = "abc";
    var badCharacterTable = Array.Empty<int>();

    var result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 1, 2, 3, badCharacterTable, false);

    Assert.Equal(2, result);
}

    }
}
