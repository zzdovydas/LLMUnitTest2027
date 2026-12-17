using Xunit;

namespace focal.Tests
{
    public class Method_id_307Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Merge_MergesTwoSortedHalves_CorrectlyMerges() {
    var instance = new Method_id_307();
    int[] arr = {1, 3, 5, 2, 4, 6};
    int[] expected = {1, 2, 3, 4, 5, 6};
    instance.Merge(arr, 0, 2, 5);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_LeftHalfSmallerLength_CorrectlyMerges() {
    var instance = new Method_id_307();
    int[] arr = {1, 4, 2};
    int[] expected = {1, 2, 4};
    instance.Merge(arr, 0, 1, 2);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_RightHalfSmallerLength_CorrectlyMerges() {
    var instance = new Method_id_307();
    int[] arr = {3, 1};
    int[] expected = {1, 3};
    instance.Merge(arr, 0, 0, 1);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_WithRepeatedNumbers_CorrectlyMerges() {
    var instance = new Method_id_307();
    int[] arr = {1, 3, 3, 2, 3, 4};
    int[] expected = {1, 2, 3, 3, 3, 4};
    instance.Merge(arr, 0, 2, 5);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_AllLeftElementsSmallerThanRight_NoChangeInOrder() {
    var instance = new Method_id_307();
    int[] arr = {1, 2, 3, 4, 5, 6};
    int[] expected = {1, 2, 3, 4, 5, 6};
    instance.Merge(arr, 0, 2, 5);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_AllRightElementsSmallerThanLeft_OrderIsUpdated() {
    var instance = new Method_id_307();
    int[] arr = {4, 5, 6, 1, 2, 3};
    int[] expected = {1, 2, 3, 4, 5, 6};
    instance.Merge(arr, 0, 2, 5);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_SingleElementHalves_LeavesArrayUnchanged() {
    var instance = new Method_id_307();
    int[] arr = {2};
    int[] expected = {2};
    instance.Merge(arr, 0, 0, 0);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_LeftHalfHasAllSmallerElements() {
    var instance = new Method_id_307();
    int[] arr = {1, 2, 3, 4};
    int[] expected = {1, 2, 3, 4};
    instance.Merge(arr, 0, 2, 3);
    Assert.Equal(expected, arr);
}
[Fact] public void Merge_RightHalfHasAllSmallerElements() {
    var instance = new Method_id_307();
    int[] arr = {4, 5, 2, 3};
    int[] expected = {2, 3, 4, 5};
    instance.Merge(arr, 0, 1, 3);
    Assert.Equal(expected, arr);
}
[Theory] [InlineData(new int[]{2, 1}, 0, 0, 1, new int[]{1, 2})] [InlineData(new int[]{5, 6, 1, 2}, 0, 1, 3, new int[]{1, 2, 5, 6})] public void Merge_HandlesUnsortedSubarrays(int[] arr, int l, int mid, int r, int[] expected) {
    var instance = new Method_id_307();
    instance.Merge(arr, l, mid, r);
    Assert.Equal(expected, arr);
}

    }
}
