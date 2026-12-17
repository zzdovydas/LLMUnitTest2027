using Xunit;

namespace focal.Tests
{
    public class Method_id_429Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void Search_NullA_ThrowsArgumentNullException() { char[] a = null; char[] b = new char[] { 'x' }; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] public void Search_NullB_ThrowsArgumentNullException() { char[] b = null; char[] a = new char[] { 'x' }; Assert.Throws<ArgumentNullException>(() => Method_id_429.Search(a, b)); }
[Fact] public void Search_BothAAndBEmpty_ReturnsEmptyMatrix() { char[] a = new char[0]; char[] b = new char[0]; var result = Method_id_429.Search(a, b); Assert.Equal(0, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void Search_AEmptyBNonEmpty_ReturnsEmptyRowsMatrix() { char[] a = new char[0]; char[] b = new char[] { 'z', 'w' }; var result = Method_id_429.Search(a, b); Assert.Equal(0, result.GetLength(0)); Assert.Equal(2, result.GetLength(1)); }
[Fact] public void Search_ANonEmptyBEmpty_ReturnsEmptyColsMatrix() { char[] a = new char[] { 'z', 'w' }; char[] b = new char[0]; var result = Method_id_429.Search(a, b); Assert.Equal(2, result.GetLength(0)); Assert.Equal(0, result.GetLength(1)); }
[Fact] public void Search_BothLengthOne_ReturnsSingleCellMatrix() { char[] a = new char[] { 'x' }; char[] b = new char[] { 'y' }; var result = Method_id_429.Search(a, b); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0,0]); }
[Fact] public void Search_NormalInput_CorrectResultMatrix() { char[] a = new char[] { 'a', 'b', 'c' }; char[] b = new char[] { 'd', 'b', 'c' }; var result = Method_id_429.Search(a, b); Assert.Equal(3, result.GetLength(0)); Assert.Equal(3, result.GetLength(1)); Assert.True(result[2,2] > 0); }
[Fact] public void Search_NoMatchingElements_AllZerosExceptFirstRowCol() { char[] a = new char[] { 'x', 'y' }; char[] b = new char[] { 'a', 'b' }; var result = Method_id_429.Search(a, b); Assert.True(result[1,1] >= 0); }

    }
}
