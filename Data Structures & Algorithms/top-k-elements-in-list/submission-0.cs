public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        Dictionary<int,int> map = new Dictionary<int,int>();
        foreach(int item in nums)
        {
            if(!map.ContainsKey(item))
                map.Add(item,0);
            map[item]++;
        }
        var priorityQueue = new PriorityQueue<int,int>();
        foreach(var item in map)
        {
            priorityQueue.Enqueue(item.Key,item.Value);
            if(priorityQueue.Count > k)
                priorityQueue.Dequeue();
        }
        int []result = new int[k];
        for(int i=0;i<k;i++)
        {   
            result[i] = priorityQueue.Dequeue();
        }
        return result;
    }
}
