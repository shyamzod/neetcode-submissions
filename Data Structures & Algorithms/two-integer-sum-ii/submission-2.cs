public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        List<int> result = new List<int>();
        int n = numbers.Length;
        int i = 0;
        int j = n -1;

        while(i<j)
        {
            int sum = numbers[i] + numbers[j];
            if(sum == target)
            {
                result.Add(i + 1);
                result.Add(j + 1);
                break;
            }
            else if(sum < target)
                i++;
            else
                j--;
        }
        return result.ToArray();
    }
}
