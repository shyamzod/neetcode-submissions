public class Solution {
    public bool IsPalindrome(string s) {
        StringBuilder filtered = new StringBuilder();
        foreach(char c in s)
        {
            if(AlphaNum(c))
                filtered.Append(c);
        }
        int i =0;
        int j = filtered.Length-1;
        while(i<j)
        {
            if(char.ToLower(filtered[i]) != char.ToLower(filtered[j]))
                return false;
            i++;
            j--;
        }
        return true;
    }
    public bool AlphaNum(char c) {
        return (c >= 'A' && c <= 'Z' ||
                c >= 'a' && c <= 'z' ||
                c >= '0' && c <= '9');
    }
}
