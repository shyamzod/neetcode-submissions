public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string,List<string>> hashMap = new Dictionary<string,List<string>>();
        foreach(var item in strs)
        {
            int []freq = new int[26];
            foreach(char c in item)
            {
                freq[c - 'a']++;
            }
            string freqKey = string.Join(",",freq);
            if(!hashMap.ContainsKey(freqKey))
                hashMap.Add(freqKey,new List<string>());
            hashMap[freqKey].Add(item);
        }
        List<List<string>> result = new List<List<String>>();
        foreach(var key in hashMap.Keys)
        {
            result.Add(hashMap[key]);
        }
        return result;
    }
}
