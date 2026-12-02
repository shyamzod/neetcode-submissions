public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashset = new HashSet<int>();
        foreach(int val in nums)
            hashset.Add(val);
        
        if(hashset.Count != nums.Length)
            return true;
        return false;
    }
}