using Xunit;

namespace focal.Tests
{
    public class Method_id_263Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CreateLevenshteinMatrixBothEmptyStrings() { string one = ""; string two = ""; int[,] expectedMatrix = { { 0 } }; int[,] result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(expectedMatrix.GetLength(0), result.GetLength(0)); Assert.Equal(expectedMatrix.GetLength(1), result.GetLength(1)); Assert.Equal(0, result[0, 0]); }
[Fact] public void CreateLevenshteinMatrixFirstStringEmptySecondNonEmpty() { string one = ""; string two = "abc"; int[,] expectedMatrix = { { 0, 1, 2, 3 } }; int[,] result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(1, result.GetLength(0)); Assert.Equal(4, result.GetLength(1)); for (int j = 0; j <= two.Length; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void CreateLevenshteinMatrixFirstStringNonEmptySecondEmpty() { string one = "xyz"; string two = ""; int[,] expectedMatrix = { { 0 }, { 1 }, { 2 }, { 3 } }; int[,] result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(4, result.GetLength(0)); Assert.Equal(1, result.GetLength(1)); for (int i = 0; i <= one.Length; i++) { Assert.Equal(i, result[i, 0]); } }
[Fact] public void CreateLevenshteinMatrixBothNonEmptyStrings() { string one = "kitten"; string two = "sitting"; int[,] result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(one.Length + 1, result.GetLength(0)); Assert.Equal(two.Length + 1, result.GetLength(1)); for (int i = 0; i <= one.Length; i++) { Assert.Equal(i, result[i, 0]); } for (int j = 0; j <= two.Length; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void CreateLevenshteinMatrixIdenticalStrings() { string one = "test"; string two = "test"; int[,] result = Method_id_263.CreateLevenshteinMatrix(one, two); Assert.Equal(one.Length + 1, result.GetLength(0)); Assert.Equal(two.Length + 1, result.GetLength(1)); for (int i = 0; i <= one.Length; i++) { Assert.Equal(i, result[i, 0]); } for (int j = 0; j <= two.Length; j++) { Assert.Equal(j, result[0, j]); } }
[Fact] public void CreateLevenshteinMatrixFirstStringNullThrowsNullReferenceException() { string one = null; string two = "test"; Assert.Throws<NullReferenceException>(() => Method_id_263.CreateLevenshteinMatrix(one, two)); }
[Fact] public void CreateLevenshteinMatrixSecondStringNullThrowsNullReferenceException() { string one = "test"; string two = null; Assert.Throws<NullReferenceException>(() => Method_id_263.CreateLevenshteinMatrix(one, two)); }
[Fact] public void CreateLevenshteinMatrixBothStringsNullThrowsNullReferenceException() { string one = null; string two = null; Assert.Throws<NullReferenceException>(() => Method_id_263.CreateLevenshteinMatrix(one, two)); }

    }
}
