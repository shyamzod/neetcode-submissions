public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        //Bucket Sort Alogrithm

        //Setting HashMap
        Dictionary<int,int> hashMap = new Dictionary<int,int>();
        foreach(int item in nums)
        {
            if(!hashMap.ContainsKey(item))
                hashMap.Add(item,0);
            hashMap[item]++;
        }

        List<int> []freq = new List<int>[nums.Length + 1];
        //Initializing Empty List in Frequency Array

        for(int i=0;i<freq.Length;i++)
            freq[i] = new List<int>();
        
        //Filling Up Frequency Array with Frequencies

        foreach(var entry in hashMap)
            freq[entry.Value].Add(entry.Key);

        int index = 0;
        int []result = new int[k];

        //Pulling out top K Elements
        for(int i = freq.Length -1 ; i>0 && index<k ; i--)
        {
            foreach(int num in freq[i])
            {
                result[index++] = num;
                if(index == k)
                    return result;
            }
        }
        return result;

    }
}
