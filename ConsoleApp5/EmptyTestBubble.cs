using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp5;

[TestClass]
public class EmptyTestBubble
{
    [TestMethod]
    public void TestMethod1()
    {
            int[] CorrectLineup = { };
            int[] arr = { };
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
