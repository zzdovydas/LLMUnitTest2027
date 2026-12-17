using Xunit;

namespace focal.Tests
{
    public class Method_id_36Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBubbleSortEmulationWithFixedArrayProducesSortedOutput() { int[] unsorted = new int[] { 45, 23, 89, 12, 67, 34, 56, 78, 10, 19 }; int[] expected = (int[])unsorted.Clone(); Array.Sort(expected); int[] actual = (int[])unsorted.Clone(); for (int i = 0; i < actual.Length; i++) { for (int j = 0; j < actual.Length - 1; j++) { if (actual[j] > actual[j + 1]) { actual[j] = actual[j] + actual[j + 1]; actual[j + 1] = actual[j] - actual[j + 1]; actual[j] = actual[j] - actual[j + 1]; } } } Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortEmulationWithAlreadySortedArrayProducesSameOutput() { int[] unsorted = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }; int[] expected = (int[])unsorted.Clone(); int[] actual = (int[])unsorted.Clone(); for (int i = 0; i < actual.Length; i++) { for (int j = 0; j < actual.Length - 1; j++) { if (actual[j] > actual[j + 1]) { actual[j] = actual[j] + actual[j + 1]; actual[j + 1] = actual[j] - actual[j + 1]; actual[j] = actual[j] - actual[j + 1]; } } } Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortEmulationWithReverseSortedArrayProducesSortedOutput() { int[] unsorted = new int[] { 100, 90, 80, 70, 60, 50, 40, 30, 20, 10 }; int[] expected = (int[])unsorted.Clone(); Array.Sort(expected); int[] actual = (int[])unsorted.Clone(); for (int i = 0; i < actual.Length; i++) { for (int j = 0; j < actual.Length - 1; j++) { if (actual[j] > actual[j + 1]) { actual[j] = actual[j] + actual[j + 1]; actual[j + 1] = actual[j] - actual[j + 1]; actual[j] = actual[j] - actual[j + 1]; } } } Assert.Equal(expected, actual); }
[Fact] public void TestBubbleSortEmulationWithDuplicatesProducesSortedOutput() { int[] unsorted = new int[] { 5, 1, 8, 3, 5, 2, 8, 1, 5, 3 }; int[] expected = (int[])unsorted.Clone(); Array.Sort(expected); int[] actual = (int[])unsorted.Clone(); for (int i = 0; i < actual.Length; i++) { for (int j = 0; j < actual.Length - 1; j++) { if (actual[j] > actual[j + 1]) { actual[j] = actual[j] + actual[j + 1]; actual[j + 1] = actual[j] - actual[j + 1]; actual[j] = actual[j] - actual[j + 1]; } } } Assert.Equal(expected, actual); }

    }
}
