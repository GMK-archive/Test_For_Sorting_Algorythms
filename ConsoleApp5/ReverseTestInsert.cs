using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp5;

[TestClass]
public class ReverseTestInsert
{
    [TestMethod]
    public void ReverseTestInsertSort()
    {
        int[] CorrectLineup = { 1, 2, 5, 5, 6, 9 };
        int[] arr = { 1, 2, 5, 5, 6, 9 };
        BubbleSort.Sort(arr);
        if (arr.Length != CorrectLineup.Length)
        {
            Assert.Fail("The sorted array has a different length than the expected array.");
        }
        else
        {
            Assert.IsTrue(arr.SequenceEqual(CorrectLineup), "The sorted array does match the expected array.");
        }
    }
}
