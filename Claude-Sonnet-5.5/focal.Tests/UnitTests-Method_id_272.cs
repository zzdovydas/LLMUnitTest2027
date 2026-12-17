using Xunit;

namespace focal.Tests
{
    public class Method_id_272Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNoIgnoreCaseMaxOneWhenTableValueGreater() { int[] table = new int[256]; table['a'] = 5; int result = Method_id_272.ShiftPatternAfterBadCharacter("abc", 0, 0, table, false); Assert.Equal(1, result); }
[Fact] public void TestNoIgnoreCaseUsesIndexMinusTableValue() { int[] table = new int[256]; table['c'] = 0; int result = Method_id_272.ShiftPatternAfterBadCharacter("abc", 0, 2, table, false); Assert.Equal(2, result); }
[Fact] public void TestIgnoreCaseConvertsToUpper() { int[] table = new int[256]; table['A'] = 1; table['a'] = 100; int result = Method_id_272.ShiftPatternAfterBadCharacter("abc", 0, 0, table, true); Assert.Equal(1, result); }
[Fact] public void TestIgnoreCaseWithShiftAndLargeDifference() { int[] table = new int[256]; table['C'] = 1; int result = Method_id_272.ShiftPatternAfterBadCharacter("xxabc", 2, 2, table, true); Assert.Equal(3, result); }
[Fact] public void TestShiftAddedToResultWhenIgnoreCaseFalse() { int[] table = new int[256]; table['b'] = 1; int result = Method_id_272.ShiftPatternAfterBadCharacter("xabc", 1, 3, table, false); Assert.Equal(1 + Math.Max(1, 3 - 0), result); }
[Fact] public void TestNegativeTableValueIncreasesShift() { int[] table = new int[256]; table['a'] = -1; int result = Method_id_272.ShiftPatternAfterBadCharacter("a", 0, 0, table, false); Assert.Equal(1, result); }
[Fact] public void TestIndexOutOfRangeThrows() { int[] table = new int[256]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_272.ShiftPatternAfterBadCharacter("abc", 3, 1, table, false)); }

    }
}
