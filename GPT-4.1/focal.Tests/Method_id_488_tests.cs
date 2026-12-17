using Xunit;

namespace focal.Tests
{
    public class Method_id_488Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleChapterFewerProblemsThanMaxPerPage() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 5; int[] problemsPerChapter = new[] {3}; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Single(pagesWithProblems); Assert.Equal(new List<int> { 1, 2, 3 }, pagesWithProblems[0]); }
[Fact] public void TestSingleChapterExactlyMaxProblemsPerPage() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 3; int[] problemsPerChapter = new[] {3}; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Single(pagesWithProblems); Assert.Equal(new List<int> { 1, 2, 3 }, pagesWithProblems[0]); }
[Fact] public void TestSingleChapterMoreThanMaxProblemsPerPage() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 2; int[] problemsPerChapter = new[] {5}; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Equal(3, pagesWithProblems.Count); Assert.Equal(new List<int> { 1, 2 }, pagesWithProblems[0]); Assert.Equal(new List<int> { 3, 4 }, pagesWithProblems[1]); Assert.Equal(new List<int> { 5 }, pagesWithProblems[2]); }
[Fact] public void TestMultipleChaptersMixedCounts() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 2; int[] problemsPerChapter = new[] {3, 1, 4}; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Equal(4, pagesWithProblems.Count); Assert.Equal(new List<int> { 1, 2 }, pagesWithProblems[0]); Assert.Equal(new List<int> { 3 }, pagesWithProblems[1]); Assert.Equal(new List<int> { 1 }, pagesWithProblems[2]); Assert.Equal(new List<int> { 1, 2 }, pagesWithProblems[3]); Assert.Equal(new List<int> { 3, 4 }, pagesWithProblems[4]); }
[Fact] public void TestEmptyProblemsPerChapterDoesNotAddAnyPages() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 3; int[] problemsPerChapter = new int[0]; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Empty(pagesWithProblems); }
[Fact] public void TestZeroProblemsChapterIsSkipped() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 2; int[] problemsPerChapter = new[] {0,2}; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Single(pagesWithProblems); Assert.Equal(new List<int> { 1, 2 }, pagesWithProblems[0]); }
[Fact] public void TestAllChaptersZeroProblemsNoPagesAdded() { var instance = new Method_id_488(); var pagesWithProblems = new List<List<int>>(); int maxProblemsPerPage = 2; int[] problemsPerChapter = new[] {0,0}; instance.AddingProblemsToEachPage(pagesWithProblems, maxProblemsPerPage, problemsPerChapter); Assert.Empty(pagesWithProblems); }

    }
}
