public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int i = 0;
        int j = numbers.Length - 1;
        while(i<j)
        {
            int currSum = numbers[i]+numbers[j];
            if(currSum == target)
                return new int[]{++i,++j};
            else if(currSum > target)
                j--;
            else
                i++;
        }
        return null;
    }
}
