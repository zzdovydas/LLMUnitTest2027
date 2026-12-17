using Xunit;

namespace focal.Tests
{
    public class Method_id_301Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSearchReturnsNegativeOneForEmptyArray(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[0];  int result = instance.Search(5, nums, 0, -1);  Assert.Equal(-1, result);}
[Fact] public void TestSearchReturnsNegativeOneForInvalidInitialRange(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[] {10, 20, 30};  int result = instance.Search(20, nums, 2, 0);  Assert.Equal(-1, result);}
[Fact] public void TestSearchFindsElementAtMidpointOddLengthArray(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[] {10, 20, 30, 40, 50};  int result = instance.Search(30, nums, 0, 4);  Assert.Equal(2, result);}
[Fact] public void TestSearchFindsElementAtMidpointEvenLengthArray(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[] {10, 20, 30, 40};  int result = instance.Search(20, nums, 0, 3);  Assert.Equal(1, result);}
[Fact] public void TestSearchFindsElementInSingleElementArray(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[] {7};  int result = instance.Search(7, nums, 0, 0);  Assert.Equal(0, result);}
[Fact] public void TestSearchFindsElementInLeftHalfRecursivePath(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[] {10, 20, 30, 40};  int result = instance.Search(10, nums, 0, 3);  Assert.Equal(0, result);}
[Fact] public void TestSearchReturnsNegativeOneIfNotFoundInLeftHalf(){  Method_id_301 instance = new Method_id_301();  int[] nums = new int[] {10, 20, 30};  int result = instance.Search(5, nums, 0, 2);  Assert.Equal(-1, result);}
[Fact] public void TestSearchThrowsNullReferenceExceptionForNullArray(){  Method_id_301 instance = new Method_id_301();  Assert.Throws<NullReferenceException>(() => instance.Search(1, null, 0, 0));}

    }
}
