public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length == 0)
            return 0;
        HashSet<int> hashSet = new HashSet<int>();
        foreach(int num in nums)
        {
            hashSet.Add(num);
        }
        List<int> starters = new List<int>();
        foreach(int num in nums)
        {
            if(!hashSet.Contains(num - 1))
            {
                starters.Add(num);
            }
        }
        foreach(int num in starters)
        {
            Console.Write(num + "  ");
        }
        int result = 0;
        foreach(int num in starters)
        {
            int current = num;
            int streak = 0;
            while(hashSet.Contains(++current))
                streak++;
            if(streak > result)
            {
                result = streak;
            }
        }
        return result + 1;
    }
}
