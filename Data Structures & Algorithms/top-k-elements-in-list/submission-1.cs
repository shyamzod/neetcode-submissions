public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        List<int> []freq = new List<int>[nums.Length+1];
        var map = new Dictionary<int,int>();
        foreach(int num in nums)
        {
            if(!map.ContainsKey(num))
                map.Add(num,0);
            map[num]++;
        }
        for(int i=0;i<freq.Length;i++)
        {
            freq[i] = new List<int>();
        }
        foreach(var entry in map)
        {
            freq[entry.Value].Add(entry.Key);
        }
        int []res = new int[k];
        int index=0;
        for(int i=freq.Length-1;i>0 && index<k;i--)
        {
            foreach(int number in freq[i])
            {
                res[index++] = number;
                if(k == index)
                    return res;
            }
        }
        return res;
    }
}
