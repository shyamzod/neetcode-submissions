public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> map = new Dictionary<int,int>();
        for(int i=0;i<nums.Length;i++)
        {
            int search = target - nums[i];
            if(map.ContainsKey(search))
                return new int[]{map[search],i};
            map.Add(nums[i],i);
        }
        return null;
    }
}
