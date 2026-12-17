using Xunit;

namespace focal.Tests
{
    public class Method_id_382Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindMaxThrowsArgumentNullExceptionForNullInput() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = null; Assert.Throws<ArgumentNullException>(() => instance.FindMax(palindromeLengths)); }
[Fact] public void FindMaxReturnsMinValueForEmptyArray() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = new int[0]; int result = instance.FindMax(palindromeLengths); Assert.Equal(int.MinValue, result); }
[Fact] public void FindMaxReturnsCorrectMaximumForPositiveNumbers() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {1, 5, 2, 8, 3}; int result = instance.FindMax(palindromeLengths); Assert.Equal(8, result); }
[Fact] public void FindMaxReturnsCorrectMaximumForNegativeNumbers() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {-10, -5, -20, -1}; int result = instance.FindMax(palindromeLengths); Assert.Equal(-1, result); }
[Fact] public void FindMaxReturnsCorrectMaximumForMixedNumbers() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {-5, 0, 10, -2, 7}; int result = instance.FindMax(palindromeLengths); Assert.Equal(10, result); }
[Fact] public void FindMaxReturnsCorrectMaximumForSingleElementArray() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {42}; int result = instance.FindMax(palindromeLengths); Assert.Equal(42, result); }
[Fact] public void FindMaxReturnsMinValueWhenItsTheMaximum() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {int.MinValue}; int result = instance.FindMax(palindromeLengths); Assert.Equal(int.MinValue, result); }
[Fact] public void FindMaxReturnsMaxValueWhenItsTheMaximum() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {1, 5, int.MaxValue, 2}; int result = instance.FindMax(palindromeLengths); Assert.Equal(int.MaxValue, result); }
[Fact] public void FindMaxReturnsCorrectMaximumForDuplicateNumbers() { Method_id_382 instance = new Method_id_382(); int[] palindromeLengths = {7, 7, 7, 7}; int result = instance.FindMax(palindromeLengths); Assert.Equal(7, result); }

    }
}
