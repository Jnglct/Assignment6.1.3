namespace Assignment6._1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = ZeroToTheRight.GetZeroToTheRight(new int[] { 0,1,0,3,12});
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write(arr[i] + " ");
            }
        }
    }
    class ZeroToTheRight
    {
        public static int[] GetZeroToTheRight(int[] arr)
        {
            int position = 0;
            for (int i = 0; i < arr.Length ; i++)
            {
                if (arr[i] != 0 )
                {
                    arr[position] = arr[i];
                    position++;
                }
            }
            while (position < arr.Length)
            {
                arr[position] = 0;
                position++;
            }
            return arr;
        }
    }
}
