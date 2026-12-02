public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string,List<String>> map = new Dictionary<string,List<string>>();
        foreach(string item in strs)
        {
            char []charArray = item.ToCharArray();
            Array.Sort(charArray);
            string sorted = new string(charArray);
            if(!map.ContainsKey(sorted))
                map.Add(sorted,new List<string>());
            map[sorted].Add(item);
        }
        List<List<string>> result = new List<List<string>>();
        foreach(string key in map.Keys)
        {
            result.Add(map[key]);
        }
        return result;
    }
}
