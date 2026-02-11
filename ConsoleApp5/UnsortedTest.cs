namespace ConsoleApp5;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class UnsortedTest
{
    [TestMethod]
    public void UnsortedTestBubble()
    {
        int[] CorrectLineup = { 1, 2, 5, 5, 6, 9 };
        int[] arr = { 5, 2, 9, 1, 5, 6 };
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
