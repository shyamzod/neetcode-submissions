public class Solution {
    public int ClimbStairs(int n) {     
        int []dp = new int[n + 1];
        Array.Fill(dp,-1);
        return Solve(n,dp);
    }
    public int Solve(int n,int []dp)
    {
        if(n == 0 || n == 1)
            return 1;
        
        if(dp[n] != -1)
            return dp[n];

        int oneStep = Solve(n-1,dp);
        int twoStep = Solve(n-2,dp);

        dp[n] = oneStep + twoStep;

        return dp[n];
    }
}
