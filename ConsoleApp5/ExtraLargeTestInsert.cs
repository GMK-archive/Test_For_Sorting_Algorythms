using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ConsoleApp5;

[TestClass]
public class ExtraLargeTestInsert
{
    [TestMethod]
    public void ExtraLargeTestInsertSort()
    {
        int[] ThousandRandomNumbers = new int[1000];
        Random rand = new Random();
        for (int i = 0; i < ThousandRandomNumbers.Length; i++)
        {
            ThousandRandomNumbers[i] = rand.Next(1, 10000);
        }
        int[] CorrectLineup = (int[])ThousandRandomNumbers.Clone();
        Array.Sort(CorrectLineup);
        InsertSort.InsertSortMethod(ThousandRandomNumbers);
        if (!ThousandRandomNumbers.SequenceEqual(CorrectLineup))
        {
            Assert.Fail("The bubble sort did not sort the array correctly.");
        }
        else
        {
            Assert.IsTrue(true);
        }
    }
}
