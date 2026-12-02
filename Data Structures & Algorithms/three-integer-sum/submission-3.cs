public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        int arrLength = nums.Length;
        List<List<int>> result = new List<List<int>>();
        for(int i=0;i<arrLength-2;i++)
        {
            if(i>0 && nums[i]== nums[i-1])
                continue;
            int j = i+1;
            int k = arrLength - 1;
            while(j<k)
            {
                int currSum = nums[i] + nums[j] + nums[k];
                if(currSum == 0)
                {
                    List<int> temp = new List<int>{nums[i],nums[j],nums[k]};
                    result.Add(temp);
                    j++;
                    k--;
                    while(j<k && nums[j] == nums[j-1])
                        j++;
                    while(j<k && nums[k] == nums[k+1])
                        k--;
                }
                else if(currSum > 0)
                    k--;
                else
                    j++;
            }
        }
        return result;
    }
}
