using Xunit;

namespace focal.Tests
{
    public class Method_id_263Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBothInputsEmptyReturnsSingleCellZero() { var result = Method_id_263.CreateLevenshteinMatrix(string.Empty, string.Empty); Assert.Equal(1, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void TestFirstInputEmptySecondInputNonEmpty() { string one = string.Empty; string two = "abc"; var result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); for (int j = 0; j <= two.Length; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void TestSecondInputEmptyFirstInputNonEmpty() { string one = "abc"; string two = string.Empty; var result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); for (int i = 0; i <= one.Length; i++) { Assert.Equal(i, result[i, 0]); } }
[Fact] public void TestBothInputsNonEmpty() { string one = "cat"; string two = "car"; var result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(4, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); for (int i = 0; i <= one.Length; i++) { Assert.Equal(i, result[i, 0]); } for (int j = 0; j <= two.Length; j++) { Assert.Equal(j, result[0, j]); } }

    }
}
