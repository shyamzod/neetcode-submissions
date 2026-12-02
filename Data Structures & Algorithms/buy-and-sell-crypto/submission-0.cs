public class Solution {
    public int MaxProfit(int[] prices) {
        int maxSell = 0;
        int minBuy = prices[0];
        foreach(int today in prices)
        {
            maxSell = Math.Max(maxSell, today - minBuy);
            minBuy = Math.Min(minBuy,today);
        }
        return maxSell;
    }
}
