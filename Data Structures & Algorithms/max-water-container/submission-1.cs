public class Solution {
    public int MaxArea(int[] heights) {
        int i = 0;
        int j = heights.Length - 1;
        int result = 0;
        while(i < j)
        {
            int min = Math.Min(heights[i],heights[j]);
            int currentWaterLimit = min * (j-i);
            if(result < currentWaterLimit)
                result = currentWaterLimit;
            if(heights[i] > heights[j])
                j--;
            else
                i++;
        }
        return result;
    }
}
