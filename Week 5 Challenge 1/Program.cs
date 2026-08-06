//Given a non-empty array of integers nums, every element appears twice except for one.
//Find that single one

public class Solution
{
    public int FindSingleNumber(int[] nums)
    {
        System.Array.Sort(nums);

        //Check elements in pairs of two
        for (int i = 0; i < nums.Length - 1; i += 2)
        {
            if (nums[i] != nums[i + 1])
            {
                return nums[i];
            }
        }

        // If no single number is found, it would be the last element
        return nums[nums.Length - 1];
    }
}

//Test

public class Program
{
    static void Main ()
    {
        Solution solution = new Solution();
        int[] nums = { 4, 1, 2, 1, 2 };
        int singleNumber = solution.FindSingleNumber(nums);
        System.Console.WriteLine($"The single number is: {singleNumber}");
    }
}