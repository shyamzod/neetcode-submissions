public class Solution {
    public int MaxProfit(int[] prices) {
        int BuyCheap = prices[0];
        int MaxProfit = 0;
        foreach(int today in prices)
        {
            BuyCheap = Math.Min(today,BuyCheap);
            MaxProfit = Math.Max(MaxProfit,today-BuyCheap);
        }
        return MaxProfit;
    }
}
