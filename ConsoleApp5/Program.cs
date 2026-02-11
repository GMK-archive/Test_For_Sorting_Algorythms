using ConsoleApp5;
/*int[] testBubbleSort = { 5, 2, 9, 1, 5, 6 };
BubbleSort.Sort(testBubbleSort);
Console.WriteLine("Bubble Sort Unsorted Test:");
foreach (var item in testBubbleSort)
{
    Console.Write(item);
}
Console.WriteLine();
Console.WriteLine("Insert Sort Unsorted Test:");
int[] testInsertSort = { 5, 2, 9, 1, 5, 6 };
InsertSort.InsertSortMethod(testInsertSort);
foreach (var item in testInsertSort)
{
    Console.Write(item);
}*/
int[] ThousandRandomNumbers = new int[10000];
Random rand = new Random();
for (int i = 0; i < ThousandRandomNumbers.Length; i++)
{
    ThousandRandomNumbers[i] = rand.Next(1, 10000);
}
int[] CorrectLineup = (int[])ThousandRandomNumbers.Clone();
Array.Sort(CorrectLineup);
BubbleSort.Sort(ThousandRandomNumbers);
foreach (var item in ThousandRandomNumbers)
{
    Console.WriteLine(item + " ");
}