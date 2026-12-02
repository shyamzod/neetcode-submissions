public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
            return false;
            
        Dictionary<char,int> sHashMap = CreateHashMapOfString(s);
        Dictionary<char,int> tHashMap = CreateHashMapOfString(t);

        foreach(char item in sHashMap.Keys)
        {
            if(!tHashMap.ContainsKey(item) || sHashMap[item] != tHashMap[item])
                return false;
        }
        return true;
    }
    public Dictionary<char,int> CreateHashMapOfString(string a)
    {
        Dictionary<char,int> result = new Dictionary<char,int>();
        foreach(char item in a)
        {
            if(result.ContainsKey(item))
                result[item]++;
            else
                result.Add(item,1);
        }
        return result;
    }
}
