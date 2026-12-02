public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int arrLength = nums.Length;
        int []prefixSum = new int[arrLength];
        int []suffixSum = new int[arrLength];
        prefixSum[0] = 1;
        for(int i=1;i<arrLength;i++)
        {
            prefixSum[i] = prefixSum[i-1] * nums[i-1];
        }
        suffixSum[arrLength-1] = 1;
        for(int i=arrLength - 2 ;i>=0;i--)
        {
            suffixSum[i] = suffixSum[i+1] * nums[i+1];
        }
        int []result = new int[arrLength];
        for(int i=0;i<arrLength;i++)
        {
            result[i] = prefixSum[i] * suffixSum[i];
        }
        return result;
    }
}
