using Xunit;

namespace focal.Tests
{
    public class Method_id_476Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestUppercaseNoWrap() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('A', 3); Assert.Equal('D', result); }
[Fact] public void TestUppercaseWrapAround() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('Y', 3); Assert.Equal('B', result); }
[Fact] public void TestUppercaseZWrapsToA() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('Z', 1); Assert.Equal('A', result); }
[Fact] public void TestLowercaseNoWrap() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('a', 3); Assert.Equal('d', result); }
[Fact] public void TestLowercaseWrapAround() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('y', 3); Assert.Equal('b', result); }
[Fact] public void TestLowercaseZWrapsToA() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('z', 1); Assert.Equal('a', result); }
[Fact] public void TestUppercaseZeroKeyReturnsSame() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('M', 0); Assert.Equal('M', result); }
[Fact] public void TestLowercaseZeroKeyReturnsSame() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('m', 0); Assert.Equal('m', result); }
[Fact] public void TestUppercaseFullCycleReturnsSame() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('C', 26); Assert.Equal('C', result); }
[Fact] public void TestLowercaseFullCycleReturnsSame() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('c', 26); Assert.Equal('c', result); }
[Theory] [InlineData('@')] [InlineData('[')] [InlineData('`')] [InlineData('{')] [InlineData('1')] [InlineData(' ')] public void TestNonLetterCharactersUnchanged(char input) { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter(input, 5); Assert.Equal(input, result); }
[Fact] public void TestNegativeKeyReturnsSame() { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter('B', -5); Assert.Equal('B', result); }
[Theory] [InlineData('A', 'B')] [InlineData('a', 'b')] [InlineData('Z', 'A')] [InlineData('z', 'a')] public void TestBoundaryLettersKeyOne(char input, char expected) { var obj = new Method_id_476(); char result = obj.GetEncryptedLetter(input, 1); Assert.Equal(expected, result); }

    }
}
