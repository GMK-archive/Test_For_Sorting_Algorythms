using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp5;

[TestClass]
public class ExactSameElementsTestBubble
{
    [TestMethod]
    public void TheSameElementsTest()
    {
        int[] CorrectLineup = { 1, 1, 1, 1, 1, 1 };
        int[] arr = { 1, 1, 1, 1, 1, 1 };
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
