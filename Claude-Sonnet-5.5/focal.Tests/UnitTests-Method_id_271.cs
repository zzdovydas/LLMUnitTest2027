using Xunit;

namespace focal.Tests
{
    public class Method_id_271Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCaseSensitiveWithinTextUsesTableValue() { string text = "abcdef"; Span<int> table = new int[128]; table['d'] = 1; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 0, 3, 6, table, false); Assert.Equal(2, result); }
[Fact] public void TestIgnoreCaseWithinTextUsesUpperCaseTableValue() { string text = "abcdef"; Span<int> table = new int[128]; table['D'] = 2; table['d'] = 0; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 0, 3, 6, table, true); Assert.Equal(1, result); }
[Fact] public void TestCaseSensitiveIgnoresUpperCaseTableEntry() { string text = "abcdef"; Span<int> table = new int[128]; table['D'] = 2; table['d'] = 3; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 0, 3, 6, table, false); Assert.Equal(0, result); }
[Fact] public void TestShiftAtEndOfTextReturnsShiftPlusOne() { string text = "abc"; Span<int> table = new int[128]; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 0, 3, 3, table, false); Assert.Equal(1, result); }
[Fact] public void TestNonZeroShiftWithinTextAddsToShift() { string text = "abcdefgh"; Span<int> table = new int[128]; table['f'] = 2; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 2, 3, 8, table, false); Assert.Equal(3, result); }
[Fact] public void TestNonZeroShiftAtEndReturnsShiftPlusOneWithIgnoreCase() { string text = "abcde"; Span<int> table = new int[128]; int result = Method_id_271.ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(text, 2, 3, 5, table, true); Assert.Equal(3, result); }

    }
}
