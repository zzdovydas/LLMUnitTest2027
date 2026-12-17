using Xunit;

namespace focal.Tests
{
    public class Method_id_476Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestUppercaseLetterWithKeyOne() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('A', 1); Assert.Equal('B', result); }
[Fact] internal void TestUppercaseLetterWithKeyFive() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('A', 5); Assert.Equal('F', result); }
[Fact] internal void TestUppercaseLetterWraparound() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('Z', 1); Assert.Equal('A', result); }
[Fact] internal void TestUppercaseLetterWraparoundMultiple() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('Y', 3); Assert.Equal('B', result); }
[Fact] internal void TestUppercaseLetterWithKeyZero() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('A', 0); Assert.Equal('A', result); }
[Fact] internal void TestLowercaseLetterWithKeyOne() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('a', 1); Assert.Equal('b', result); }
[Fact] internal void TestLowercaseLetterWithKeyFive() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('a', 5); Assert.Equal('f', result); }
[Fact] internal void TestLowercaseLetterWraparound() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('z', 1); Assert.Equal('a', result); }
[Fact] internal void TestLowercaseLetterWraparoundMultiple() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('y', 3); Assert.Equal('b', result); }
[Fact] internal void TestLowercaseLetterWithKeyZero() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('a', 0); Assert.Equal('a', result); }
[Fact] internal void TestNonAlphabeticCharacter() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('5', 5); Assert.Equal('5', result); }
[Fact] internal void TestSpecialCharacter() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('@', 10); Assert.Equal('@', result); }
[Fact] internal void TestSpaceCharacter() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter(' ', 5); Assert.Equal(' ', result); }
[Fact] internal void TestUppercaseMidAlphabet() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('M', 13); Assert.Equal('Z', result); }
[Fact] internal void TestLowercaseMidAlphabet() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('m', 13); Assert.Equal('z', result); }
[Fact] internal void TestUppercaseFullAlphabetCycle() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('A', 26); Assert.Equal('A', result); }
[Fact] internal void TestLowercaseFullAlphabetCycle() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('a', 26); Assert.Equal('a', result); }
[Fact] internal void TestUppercaseLargeKey() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('A', 52); Assert.Equal('A', result); }
[Fact] internal void TestLowercaseLargeKey() { Method_id_476 instance = new Method_id_476(); char result = instance.GetEncryptedLetter('a', 52); Assert.Equal('a', result); }

    }
}
