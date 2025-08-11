namespace Assignment_6._1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = GenerateIntArray();
            PrintArray(nums);

            MoveZeroesToEnd(ref nums);
            PrintArray(nums);
        }

        static void PrintArray(int[] nums)
        {
            foreach (var item in nums)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        static int[] GenerateIntArray()
        {
            Random rng = new();
            int[] nums = new int[rng.Next(30)];
            for (int i = 0; i < nums.Length; i++)
            {
                nums[i] = rng.Next(2) == 0 ? rng.Next(10) : 0;
            }
            return nums;
        }

        static void MoveZeroesToEnd(ref int[] nums)
        {
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] == 0)
                {
                    for (int j = i; j < nums.Length; j++)
                    {
                        if (nums[j] != 0)
                        {
                            nums[i] = nums[j];
                            nums[j] = 0;
                            break;
                        }
                    }
                }
            }
        }
    }
}
