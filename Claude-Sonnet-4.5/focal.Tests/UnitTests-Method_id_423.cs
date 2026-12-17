using Xunit;

namespace focal.Tests
{
    public class Method_id_423Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestFlipAReturnsT() { char result = Method_id_423.Flip('A'); Assert.Equal('T', result); }
[Fact] internal void TestFlipLowercaseAReturnsT() { char result = Method_id_423.Flip('a'); Assert.Equal('T', result); }
[Fact] internal void TestFlipTReturnsA() { char result = Method_id_423.Flip('T'); Assert.Equal('A', result); }
[Fact] internal void TestFlipLowercaseTReturnsA() { char result = Method_id_423.Flip('t'); Assert.Equal('A', result); }
[Fact] internal void TestFlipGReturnsC() { char result = Method_id_423.Flip('G'); Assert.Equal('C', result); }
[Fact] internal void TestFlipLowercaseGReturnsC() { char result = Method_id_423.Flip('g'); Assert.Equal('C', result); }
[Fact] internal void TestFlipCReturnsG() { char result = Method_id_423.Flip('C'); Assert.Equal('G', result); }
[Fact] internal void TestFlipLowercaseCReturnsG() { char result = Method_id_423.Flip('c'); Assert.Equal('G', result); }
[Fact] internal void TestFlipInvalidCharacterThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip('X')); }
[Fact] internal void TestFlipNumberThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip('1')); }
[Fact] internal void TestFlipSpecialCharacterThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_423.Flip('!')); }

    }
}
