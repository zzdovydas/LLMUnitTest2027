using Xunit;

namespace focal.Tests
{
    public class Method_id_458Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAllPositivesReturnsCorrectFractions() {
    var instance = new Method_id_458();
    int[] input = {1, 2, 3};
    int length = input.Length;
    var result = instance.CountFractions(length, input);
    Assert.Equal("1.000000", result[0]);
    Assert.Equal("0.000000", result[1]);
    Assert.Equal("0.000000", result[2]);
}
[Fact] public void TestAllNegativesReturnsCorrectFractions() {
    var instance = new Method_id_458();
    int[] input = {-2, -3, -1};
    int length = input.Length;
    var result = instance.CountFractions(length, input);
    Assert.Equal("0.000000", result[0]);
    Assert.Equal("1.000000", result[1]);
    Assert.Equal("0.000000", result[2]);
}
[Fact] public void TestAllZeroesReturnsCorrectFractions() {
    var instance = new Method_id_458();
    int[] input = {0, 0, 0};
    int length = input.Length;
    var result = instance.CountFractions(length, input);
    Assert.Equal("0.000000", result[0]);
    Assert.Equal("0.000000", result[1]);
    Assert.Equal("1.000000", result[2]);
}
[Fact] public void TestMixedValuesReturnsCorrectFractions() {
    var instance = new Method_id_458();
    int[] input = {-1, 0, 1};
    int length = input.Length;
    var result = instance.CountFractions(length, input);
    Assert.Equal("0.333333", result[0]);
    Assert.Equal("0.333333", result[1]);
    Assert.Equal("0.333333", result[2]);
}
[Fact] public void TestEmptyArrayThrowsDivideByZeroException() {
    var instance = new Method_id_458();
    int[] input = new int[0];
    Assert.Throws<DivideByZeroException>(() => instance.CountFractions(0, input));
}
[Fact] public void TestLengthLessThanArrayCountThrowsNoExceptionButIgnoresTrailing() {
    var instance = new Method_id_458();
    int[] input = {1, -1, 0, 5};
    int length = 3;
    var result = instance.CountFractions(length, input);
    Assert.Equal("0.333333", result[0]);
    Assert.Equal("0.333333", result[1]);
    Assert.Equal("0.333333", result[2]);
}
[Fact] public void TestLengthGreaterThanArrayThrowsIndexOutOfRangeException() {
    var instance = new Method_id_458();
    int[] input = {1};
    Assert.Throws<IndexOutOfRangeException>(() => instance.CountFractions(2, input));
}

    }
}
