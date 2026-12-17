using Xunit;

namespace focal.Tests
{
    public class Method_id_451Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindAllCombinationsValidStringPrintsCombinations() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_451.FindAllCombinations("abc", 3); var expected = "a" + Environment.NewLine + "b" + Environment.NewLine + "c" + Environment.NewLine + "ab" + Environment.NewLine + "bc" + Environment.NewLine + "abc" + Environment.NewLine; Assert.Equal(expected, sw.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestFindAllCombinationsZeroNPrintsNothing() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_451.FindAllCombinations("abc", 0); Assert.Equal(string.Empty, sw.ToString()); } } finally { Console.SetOut(originalOut); } }
[Fact] public void TestFindAllCombinationsNIsGreaterThanStringLengthThrowsArgumentOutOfRangeException() { Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_451.FindAllCombinations("a", 2)); }
[Fact] public void TestFindAllCombinationsNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_451.FindAllCombinations(null, 1)); }
[Fact] public void TestFindAllCombinationsNIsLessThanStringLengthPrintsCombinations() { var originalOut = Console.Out; try { using (var sw = new System.IO.StringWriter()) { Console.SetOut(sw); Method_id_451.FindAllCombinations("abc", 1); var expected = "a" + Environment.NewLine; Assert.Equal(expected, sw.ToString()); } } finally { Console.SetOut(originalOut); } }

    }
}
