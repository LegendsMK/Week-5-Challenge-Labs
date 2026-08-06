// Given an array nums containing n distinct numbers in the range [0, n],
// return the only number in the range that is missing from the array

public class Solution
{
    public int ReturnMissingNumber(int[] nums)
    {
        int n = nums.Length;

        //use Gauss' formula to calculate expected sum
        int expectedSum = n * (n + 1) / 2;

        //Calculate the actual sum of the numbers in the array
        int actualSum = 0;
        foreach (int num in nums)
        {
            actualSum += num;
        }

        //The difference between the expected sum and the actual sum will always result in the missing number
        return expectedSum - actualSum;
    }
}

//Test
class Program
{
    public static void Main()
    {
        Solution solution = new Solution();

        //Test Case 1
        int[] test1 = {3,0,1};
        Console.WriteLine($"Test 1 Expected: 2 | Actual: {solution.ReturnMissingNumber(test1)}");

        //Test Case 2
        int[] test2 = { 0, 1 };
        Console.WriteLine($"Test 2 Expected: 2 | Actual: {solution.ReturnMissingNumber(test2)}");

        //Test Case 3
        int[] test3 = { 9, 6, 4, 2, 3, 5, 7, 0, 1 };
        Console.WriteLine($"Test 3 Expected: 8 | Actual: {solution.ReturnMissingNumber(test3)}");
    }
}