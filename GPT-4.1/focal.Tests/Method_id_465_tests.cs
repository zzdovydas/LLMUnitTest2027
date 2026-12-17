using Xunit;

namespace focal.Tests
{
    public class Method_id_465Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int result = Method_id_465.Find(array, 10); Assert.Equal(-1, result); }
[Fact] public void TestElementFoundAtStart() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 1); Assert.Equal(0, result); }
[Fact] public void TestElementFoundAtEnd() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 9); Assert.Equal(4, result); }
[Fact] public void TestElementFoundInMiddle() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 5); Assert.Equal(2, result); }
[Fact] public void TestElementNotFoundLowerThanAny() { int[] array = new int[] { 2, 4, 6, 8, 10 }; int result = Method_id_465.Find(array, 1); Assert.Equal(-1, result); }
[Fact] public void TestElementNotFoundGreaterThanAny() { int[] array = new int[] { 2, 4, 6, 8, 10 }; int result = Method_id_465.Find(array, 12); Assert.Equal(-1, result); }
[Fact] public void TestElementNotFoundWithinRange() { int[] array = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_465.Find(array, 8); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementFound() { int[] array = new int[] { 42 }; int result = Method_id_465.Find(array, 42); Assert.Equal(0, result); }
[Fact] public void TestSingleElementNotFound() { int[] array = new int[] { 42 }; int result = Method_id_465.Find(array, 99); Assert.Equal(-1, result); }
[Fact] public void TestTwoElementsFoundFirst() { int[] array = new int[] { 2, 4 }; int result = Method_id_465.Find(array, 2); Assert.Equal(0, result); }
[Fact] public void TestTwoElementsFoundSecond() { int[] array = new int[] { 2, 4 }; int result = Method_id_465.Find(array, 4); Assert.Equal(1, result); }
[Fact] public void TestTwoElementsNotFound() { int[] array = new int[] { 2, 4 }; int result = Method_id_465.Find(array, 3); Assert.Equal(-1, result); }

    }
}
