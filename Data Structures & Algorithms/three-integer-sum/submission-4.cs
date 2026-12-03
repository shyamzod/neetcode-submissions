public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Dictionary<int,int> hashMap = new Dictionary<int,int>();
        int n = nums.Length;
        for(int i=0;i<n;i++)
        {
            if(!hashMap.ContainsKey(nums[i]))
                hashMap.Add(nums[i],i);
            hashMap[nums[i]] = i;
        }
        List<List<int>> result = new List<List<int>>();
        HashSet<string> seen = new HashSet<string>();
        for(int i=0;i<n;i++)
        {
            for(int j=i+1;j<n;j++)
            {
                int target = 0 - nums[i] - nums[j];

                if(hashMap.ContainsKey(target) && hashMap[target] !=i && hashMap[target] != j)
                {
                    List<int> temp = new List<int>{nums[i],nums[j],target};
                    int []arr = temp.ToArray();
                    Array.Sort(arr);
                    string key = string.Join(",",arr);
                    if(!seen.Contains(key))
                    {
                        seen.Add(key);
                        result.Add(temp);
                    }
                }

            }
        }
        return result;
    }
}
