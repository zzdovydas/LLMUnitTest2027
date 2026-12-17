using Xunit;

namespace focal.Tests
{
    public class Method_id_426Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestElementAtMidReturnsMid() { int[] arr = new int[] { 10, 20, 30 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 20, 0, 2); Assert.Equal(1, result); }
[Fact] public void TestLowEqualsHighReturnsMinusOne() { int[] arr = new int[] { 10, 20, 30 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 10, 0, 0); Assert.Equal(-1, result); }
[Fact] public void TestLowGreaterThanHighReturnsMinusOne() { int[] arr = new int[] { 10, 20, 30 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 15, 2, 1); Assert.Equal(-1, result); }
[Fact] public void TestElementLessThanMidRecursesAndFindsElement() { int[] arr = new int[] { 10, 20, 30, 40, 50, 60, 70 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 20, 0, 6); Assert.Equal(1, result); }
[Fact] public void TestElementGreaterThanMidRecursesAndFindsElement() { int[] arr = new int[] { 10, 20, 30, 40, 50, 60, 70 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 60, 0, 6); Assert.Equal(5, result); }
[Fact] public void TestElementLessThanMidRecursesAndReturnsMinusOneWhenNotFound() { int[] arr = new int[] { 10, 20, 30 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 10, 0, 2); Assert.Equal(-1, result); }
[Fact] public void TestElementGreaterThanMidRecursesAndReturnsMinusOneWhenNotFound() { int[] arr = new int[] { 10, 20, 30 }; int result = Method_id_426.BinarySearchRecursiveAux(arr, 30, 0, 2); Assert.Equal(-1, result); }

    }
}
