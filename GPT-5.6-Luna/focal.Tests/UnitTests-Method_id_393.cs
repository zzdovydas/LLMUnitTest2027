using Xunit;

namespace focal.Tests
{
    public class Method_id_393Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestMergeEmptyArraysReturnsEmpty() {
    var left = new int[0];
    var right = new int[0];
    var actual = Method_id_393.merge(left, right);
    Assert.Empty(actual);
}
[Fact]
void TestMergeLeftArrayOnlyReturnsLeftValues() {
    var left = new[] { -3, 0, 4 };
    var right = new int[0];
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { -3, 0, 4 }, actual);
}
[Fact]
void TestMergeRightArrayOnlyReturnsRightValues() {
    var left = new int[0];
    var right = new[] { -2, 1, 7 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { -2, 1, 7 }, actual);
}
[Fact]
void TestMergeChoosesLeftWhenLeftValueIsSmaller() {
    var left = new[] { 1 };
    var right = new[] { 2 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { 1, 2 }, actual);
}
[Fact]
void TestMergeChoosesRightWhenRightValueIsSmaller() {
    var left = new[] { 2 };
    var right = new[] { 1 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { 1, 2 }, actual);
}
[Fact]
void TestMergeChoosesLeftWhenValuesAreEqual() {
    var left = new[] { 5 };
    var right = new[] { 5 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { 5, 5 }, actual);
}
[Fact]
void TestMergeDrainsRightAfterLeftIsExhausted() {
    var left = new[] { 1, 4 };
    var right = new[] { 2, 3, 5 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { 1, 2, 3, 4, 5 }, actual);
}
[Fact]
void TestMergeDrainsLeftAfterRightIsExhausted() {
    var left = new[] { 2, 3, 5 };
    var right = new[] { 1, 4 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { 1, 2, 3, 4, 5 }, actual);
}
[Fact]
void TestMergePreservesDuplicateValuesInSortedOrder() {
    var left = new[] { 1, 2, 2, 6 };
    var right = new[] { 2, 2, 5 };
    var actual = Method_id_393.merge(left, right);
    Assert.Equal(new[] { 1, 2, 2, 2, 2, 5, 6 }, actual);
}
[Fact]
void TestMergeThrowsWhenLeftIsNull() {
    var right = new[] { 1 };
    Assert.Throws<System.NullReferenceException>(() => Method_id_393.merge(null, right));
}
[Fact]
void TestMergeThrowsWhenRightIsNull() {
    var left = new[] { 1 };
    Assert.Throws<System.NullReferenceException>(() => Method_id_393.merge(left, null));
}

    }
}
