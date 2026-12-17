using Xunit;

namespace focal.Tests
{
    public class Method_id_459Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestGetSequenceWithZeroCount() { var result = Method_id_459.GetSequence(0); Assert.NotNull(result); Assert.Equal(2, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); }
[Fact] internal void TestGetSequenceWithOneCount() { var result = Method_id_459.GetSequence(1); Assert.NotNull(result); Assert.Equal(3, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(1, result[2]); }
[Fact] internal void TestGetSequenceWithTwoCount() { var result = Method_id_459.GetSequence(2); Assert.NotNull(result); Assert.Equal(4, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(1, result[2]); Assert.Equal(2, result[3]); }
[Fact] internal void TestGetSequenceWithFiveCount() { var result = Method_id_459.GetSequence(5); Assert.NotNull(result); Assert.Equal(7, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(1, result[2]); Assert.Equal(2, result[3]); Assert.Equal(3, result[4]); Assert.Equal(5, result[5]); Assert.Equal(8, result[6]); }
[Fact] internal void TestGetSequenceWithTenCount() { var result = Method_id_459.GetSequence(10); Assert.NotNull(result); Assert.Equal(12, result.Count); Assert.Equal(0, result[0]); Assert.Equal(1, result[1]); Assert.Equal(1, result[2]); Assert.Equal(2, result[3]); Assert.Equal(3, result[4]); Assert.Equal(5, result[5]); Assert.Equal(8, result[6]); Assert.Equal(13, result[7]); Assert.Equal(21, result[8]); Assert.Equal(34, result[9]); Assert.Equal(55, result[10]); Assert.Equal(89, result[11]); }
[Fact] internal void TestGetSequenceReturnsListOfCorrectLength() { var result = Method_id_459.GetSequence(3); Assert.Equal(5, result.Count); }
[Fact] internal void TestGetSequenceFirstElementIsZero() { var result = Method_id_459.GetSequence(5); Assert.Equal(0, result[0]); }
[Fact] internal void TestGetSequenceSecondElementIsOne() { var result = Method_id_459.GetSequence(5); Assert.Equal(1, result[1]); }

    }
}
