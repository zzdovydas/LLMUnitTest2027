using Xunit;

namespace focal.Tests
{
    public class Method_id_272Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCaseSensitiveCharacterUsesMinimumShift() { var text = "xabc"; var shift = 1; var index = 2; var badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['c'] = 5; var result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(2, result); }
[Fact] public void TestIgnoreCaseConvertsCharacterAndUsesCalculatedShift() { var text = "xxabcde"; var shift = 2; var index = 3; var badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['D'] = 0; badCharacterTable['d'] = 100; var result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, true); Assert.Equal(5, result); }
[Fact] public void TestExactUnitDifferenceReturnsMinimumShift() { var text = "abc"; var shift = 0; var index = 2; var badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['c'] = 1; var result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, false); Assert.Equal(1, result); }
[Fact] public void TestZeroIndexAndShiftReturnsOne() { var text = "a"; var shift = 0; var index = 0; var badCharacterTable = new int[char.MaxValue + 1]; badCharacterTable['A'] = 0; var result = Method_id_272.ShiftPatternAfterBadCharacter(text, shift, index, badCharacterTable, true); Assert.Equal(1, result); }

    }
}
