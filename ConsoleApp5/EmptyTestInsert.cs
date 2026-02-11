using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp5;

[TestClass]
public class EmptyTestInsert
{
    [TestMethod]
    public void EmptyTestInsertTest()
    {
        int[] CorrectLineup = { };
        int[] arr = { };
        InsertSort.InsertSortMethod(arr);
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
