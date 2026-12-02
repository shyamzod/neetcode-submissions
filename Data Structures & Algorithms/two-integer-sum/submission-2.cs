public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        int n = nums.Length;
        int []result = new int[2];
        Dictionary<int,int> hashMap =  new Dictionary<int,int>();
        for(int i=0;i<n;i++)
        {
            hashMap[nums[i]] = i;
        }
        for(int i=0;i<n;i++)
        {
            int j = target-nums[i];
            if(hashMap.ContainsKey(j) && hashMap[j] != i)
            {
                result[0] = i;
                result[1] = hashMap[j];
                break;
            }
        }
        return result;
    }
}
