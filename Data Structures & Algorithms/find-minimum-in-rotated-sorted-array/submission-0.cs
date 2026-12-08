public class Solution {
    public int FindMin(int[] nums) {
        int min = Int32.MaxValue;

        foreach(int item in nums)
        {
            min = Math.Min(item,min);
        }
        return min;
    }
}
