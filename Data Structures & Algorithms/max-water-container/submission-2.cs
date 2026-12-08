public class Solution {
    public int MaxArea(int[] heights) {
        int max = 0;

        int n = heights.Length;

        int left = 0;
        int right = n - 1;

        while(left < right)
        {
            int min = Math.Min(heights[left],heights[right]);
            int area = min * (right - left);
            max = Math.Max(area,max);

            if(heights[left] < heights[right])
                left++;
            else
                right--;
        }
        return max;
    }
}
