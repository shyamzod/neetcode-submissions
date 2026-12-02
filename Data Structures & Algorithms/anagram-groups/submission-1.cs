public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string,List<string>> hashMap = new Dictionary<string,List<string>>();
        foreach(string s in strs)
        {
            char []charArray = s.ToCharArray();
            Array.Sort(charArray);
            var sorted = new String(charArray);
            if(!hashMap.ContainsKey(sorted))
            {
                hashMap.Add(sorted,new List<string>());
            }
            hashMap[sorted].Add(s);
        }
        List<List<string>> result = new List<List<string>>();
        foreach(var key in hashMap.Keys)
        {
            result.Add(hashMap[key]);
        }
        return result;
    }
}
