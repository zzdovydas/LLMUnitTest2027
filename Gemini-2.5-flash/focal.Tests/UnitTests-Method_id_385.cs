using Xunit;

namespace focal.Tests
{
    public class Method_id_385Tests
    {
        // Generated tests will be inserted below.
        [Fact]public void FindFirstRecurringCharEmptyArrayReturnsZero(){int[] arr = new int[0];int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(0, result);}
[Fact]public void FindFirstRecurringCharNoRecurringCharactersReturnsZero(){int[] arr = new int[]{1,2,3,4,5};int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(0, result);}
[Fact]public void FindFirstRecurringCharFirstElementIsRecurring(){int[] arr = new int[]{1,2,3,1};int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(1, result);}
[Fact]public void FindFirstRecurringCharMiddleElementIsRecurring(){int[] arr = new int[]{1,2,3,2,4};int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(2, result);}
[Fact]public void FindFirstRecurringCharMultipleRecurringReturnsFirst(){int[] arr = new int[]{1,2,3,2,4,3};int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(2, result);}
[Fact]public void FindFirstRecurringCharWithNegativeNumbers(){int[] arr = new int[]{-1,-2,-3,-1};int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(-1, result);}
[Fact]public void FindFirstRecurringCharWithZeroAsRecurring(){int[] arr = new int[]{1,0,2,0,3};int result = Method_id_385.FindFirstRecurringChar(arr);Assert.Equal(0, result);}
[Fact]public void FindFirstRecurringCharNullInputThrowsNullReferenceException(){int[] arr = null;Assert.Throws<NullReferenceException>(() => Method_id_385.FindFirstRecurringChar(arr));}

    }
}
