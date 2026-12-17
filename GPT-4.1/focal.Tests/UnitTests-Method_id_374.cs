using Xunit;

namespace focal.Tests
{
    public class Method_id_374Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindBothZeroReturnsZero() {
    var result = Method_id_374.Find(0, 0);
    Assert.Equal(0, result);
}
[Fact] public void FindAZeroReturnsB() {
    var result = Method_id_374.Find(0, 7);
    Assert.Equal(7, result);
}
[Fact] public void FindBZeroReturnsA() {
    var result = Method_id_374.Find(5, 0);
    Assert.Equal(5, result);
}
[Fact] public void FindNegativeAValueNormalizes() {
    var result = Method_id_374.Find(-6, 8);
    Assert.Equal(2, result);
}
[Fact] public void FindNegativeBValueNormalizes() {
    var result = Method_id_374.Find(6, -8);
    Assert.Equal(2, result);
}
[Fact] public void FindBothNegativeValuesNormalizes() {
    var result = Method_id_374.Find(-24, -18);
    Assert.Equal(6, result);
}
[Fact] public void FindAEvenBOdd() {
    var result = Method_id_374.Find(8, 3);
    Assert.Equal(1, result);
}
[Fact] public void FindAOddBEven() {
    var result = Method_id_374.Find(9, 4);
    Assert.Equal(1, result);
}
[Fact] public void FindBothEven() {
    var result = Method_id_374.Find(16, 8);
    Assert.Equal(8, result);
}
[Fact] public void FindBothOddAGreaterThanB() {
    var result = Method_id_374.Find(21, 15);
    Assert.Equal(3, result);
}
[Fact] public void FindBothOddALessThanB() {
    var result = Method_id_374.Find(9, 15);
    Assert.Equal(3, result);
}

    }
}
