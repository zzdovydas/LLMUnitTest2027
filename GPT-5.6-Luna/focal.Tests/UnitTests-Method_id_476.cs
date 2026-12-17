using Xunit;

namespace focal.Tests
{
    public class Method_id_476Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestUppercaseLetterWithoutWrap() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('A', 1);
    Assert.Equal('B', result);
}
[Fact]
void TestUppercaseLetterWrapsAtZ() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('Z', 1);
    Assert.Equal('A', result);
}
[Fact]
void TestUppercaseLetterWithZeroKeyRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('M', 0);
    Assert.Equal('M', result);
}
[Fact]
void TestUppercaseLetterWrapsMultipleTimes() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('Y', 3);
    Assert.Equal('B', result);
}
[Fact]
void TestLowercaseLetterWithoutWrap() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('a', 1);
    Assert.Equal('b', result);
}
[Fact]
void TestLowercaseLetterWrapsAtZ() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('z', 1);
    Assert.Equal('a', result);
}
[Fact]
void TestLowercaseLetterWithZeroKeyRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('m', 0);
    Assert.Equal('m', result);
}
[Fact]
void TestLowercaseLetterWrapsMultipleTimes() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('y', 3);
    Assert.Equal('b', result);
}
[Fact]
void TestNegativeKeyLeavesUppercaseLetterUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('Q', -1);
    Assert.Equal('Q', result);
}
[Fact]
void TestCharacterAtUppercaseLowerBoundaryRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('@', 5);
    Assert.Equal('@', result);
}
[Fact]
void TestCharacterAtUppercaseUpperBoundaryRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('[', 5);
    Assert.Equal('[', result);
}
[Fact]
void TestCharacterAtLowercaseLowerBoundaryRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('`', 5);
    Assert.Equal('`', result);
}
[Fact]
void TestCharacterAtLowercaseUpperBoundaryRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('{', 5);
    Assert.Equal('{', result);
}
[Fact]
void TestDigitRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('5', 10);
    Assert.Equal('5', result);
}
[Fact]
void TestNonAsciiCharacterRemainsUnchanged() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('\u00E9', 10);
    Assert.Equal('\u00E9', result);
}
[Fact]
void TestUppercaseLetterReturnsToOriginalAfterFullCycle() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('A', 26);
    Assert.Equal('A', result);
}
[Fact]
void TestLowercaseLetterReturnsToOriginalAfterFullCycle() {
    var sut = new Method_id_476();
    var result = sut.GetEncryptedLetter('a', 26);
    Assert.Equal('a', result);
}

    }
}
