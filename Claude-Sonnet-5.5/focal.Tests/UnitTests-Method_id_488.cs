using Xunit;

namespace focal.Tests
{
    public class Method_id_488Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyChaptersAddsNoPages() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 3, new int[0]); Assert.Empty(pages); }
[Fact] public void TestChapterWithZeroProblemsAddsNoPages() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 3, new int[] { 0 }); Assert.Empty(pages); }
[Fact] public void TestProblemsExactMultipleOfMaxPerPage() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 2, new int[] { 4 }); Assert.Equal(2, pages.Count); Assert.Equal(new List<int> { 1, 2 }, pages[0]); Assert.Equal(new List<int> { 3, 4 }, pages[1]); }
[Fact] public void TestProblemsNotMultipleOfMaxPerPageAddsRemainderPage() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 2, new int[] { 5 }); Assert.Equal(3, pages.Count); Assert.Equal(new List<int> { 1, 2 }, pages[0]); Assert.Equal(new List<int> { 3, 4 }, pages[1]); Assert.Equal(new List<int> { 5 }, pages[2]); }
[Fact] public void TestFewerProblemsThanMaxPerPageAddsSinglePage() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 5, new int[] { 2 }); Assert.Single(pages); Assert.Equal(new List<int> { 1, 2 }, pages[0]); }
[Fact] public void TestMultipleChaptersRestartPageNumbering() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 2, new int[] { 3, 2 }); Assert.Equal(3, pages.Count); Assert.Equal(new List<int> { 1, 2 }, pages[0]); Assert.Equal(new List<int> { 3 }, pages[1]); Assert.Equal(new List<int> { 1, 2 }, pages[2]); }
[Fact] public void TestMaxOneProblemPerPage() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 1, new int[] { 3 }); Assert.Equal(3, pages.Count); Assert.Equal(new List<int> { 1 }, pages[0]); Assert.Equal(new List<int> { 2 }, pages[1]); Assert.Equal(new List<int> { 3 }, pages[2]); }
[Fact] public void TestExistingPagesArePreserved() { var instance = new Method_id_488(); var pages = new List<List<int>> { new List<int> { 99 } }; instance.AddingProblemsToEachPage(pages, 2, new int[] { 1 }); Assert.Equal(2, pages.Count); Assert.Equal(new List<int> { 99 }, pages[0]); Assert.Equal(new List<int> { 1 }, pages[1]); }
[Fact] public void TestZeroMaxProblemsPerPagePutsAllProblemsOnOnePage() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 0, new int[] { 3 }); Assert.Single(pages); Assert.Equal(new List<int> { 1, 2, 3 }, pages[0]); }
[Fact] public void TestMixedZeroAndNonZeroChapters() { var instance = new Method_id_488(); var pages = new List<List<int>>(); instance.AddingProblemsToEachPage(pages, 3, new int[] { 0, 3, 0, 1 }); Assert.Equal(2, pages.Count); Assert.Equal(new List<int> { 1, 2, 3 }, pages[0]); Assert.Equal(new List<int> { 1 }, pages[1]); }

    }
}
