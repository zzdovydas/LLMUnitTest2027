using Xunit;

namespace focal.Tests
{
    public class Method_id_408Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void WalkBackwardsHandlesAllMatchCase() { char[,] matrix = new char[4, 4]; matrix[3, 3] = 's'; matrix[2, 2] = 's'; matrix[1, 1] = 's'; string resAIn = "ABC"; string resBIn = "PQR"; string expectedResA = "ABC"; string expectedResB = "PQR"; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesAllDeleteCase() { char[,] matrix = new char[4, 4]; matrix[3, 3] = 'd'; matrix[3, 2] = 'd'; matrix[3, 1] = 'd'; string resAIn = "ABC"; string resBIn = "PQR"; string expectedResA = "ABC"; string expectedResB = "---"; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesAllInsertCase() { char[,] matrix = new char[4, 4]; matrix[3, 3] = 'i'; matrix[2, 3] = 'i'; matrix[1, 3] = 'i'; string resAIn = "ABC"; string resBIn = "PQR"; string expectedResA = "---"; string expectedResB = "PQR"; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesMixedOperations() { char[,] matrix = new char[4, 4]; matrix[3, 3] = 's'; matrix[2, 2] = 'd'; matrix[2, 1] = 'i'; matrix[1, 1] = 's'; string resAIn = "ABC"; string resBIn = "XYZ"; string expectedResA = "A-BC"; string expectedResB = "XY-Z"; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesEmptyInitialResA() { char[,] matrix = new char[1, 2]; string resAIn = ""; string resBIn = "X"; string expectedResA = ""; string expectedResB = ""; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesEmptyInitialResB() { char[,] matrix = new char[2, 1]; string resAIn = "A"; string resBIn = ""; string expectedResA = ""; string expectedResB = ""; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesBothEmptyInitialStrings() { char[,] matrix = new char[1, 1]; string resAIn = ""; string resBIn = ""; string expectedResA = ""; string expectedResB = ""; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesResADepletedFirst() { char[,] matrix = new char[3, 2]; matrix[2, 1] = 'd'; string resAIn = "A"; string resBIn = "XY"; string expectedResA = "A"; string expectedResB = "-"; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }
[Fact] public void WalkBackwardsHandlesResBDepletedFirst() { char[,] matrix = new char[2, 3]; matrix[1, 2] = 'i'; string resAIn = "XY"; string resBIn = "A"; string expectedResA = "-"; string expectedResB = "A"; Method_id_408.WalkBackwards(matrix, ref resAIn, ref resBIn); Assert.Equal(expectedResA, resAIn); Assert.Equal(expectedResB, resBIn); }

    }
}
