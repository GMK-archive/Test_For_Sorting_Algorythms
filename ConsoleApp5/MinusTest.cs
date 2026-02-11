using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp5;

[TestClass]
public class MinusTest
{
    [TestMethod]
    public void MinusTestFunc()
    {
        int[] InsertSortTest = { -5, -10, -3, -1, -7 };
        int[] BubbleSortTest = { -5, -10, -3, -1, -7 };
        int[] CorrectLineup = { -10, -7, -5, -3, -1 };
        InsertSort.InsertSortMethod(InsertSortTest);
        BubbleSort.Sort(BubbleSortTest);
        if (InsertSortTest.SequenceEqual(CorrectLineup) && BubbleSortTest.SequenceEqual(CorrectLineup))
        {
            Assert.IsTrue(true);
        }
        else
        {
            Assert.Fail("The sorted array has a different length than the expected array.");
        }
    
    }
}
