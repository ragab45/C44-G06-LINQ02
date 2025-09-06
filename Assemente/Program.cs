namespace Assemente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1- P1
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            int oddCount = Arr.Count(n => n % 2 != 0);
            Console.WriteLine("Odd numbers count = " + oddCount);

            #endregion
        }
    }
}
