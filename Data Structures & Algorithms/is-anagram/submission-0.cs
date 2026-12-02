public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length)
            return false;
        
        Dictionary<char,int> map1 = PrepareHashMap(s);
        Dictionary<char,int> map2 = PrepareHashMap(t);

        return CompareHashMaps(map1,map2);

    }
    public Dictionary<char,int> PrepareHashMap(string s)
    {
        Dictionary<char,int> map = new Dictionary<char,int>();
        foreach(char c in s)
        {
            if(!map.ContainsKey(c))
                map.Add(c,0);
            map[c]++;
        }
        return map;
    }
    public bool CompareHashMaps(Dictionary<char,int> map1,Dictionary<char,int> map2)
    {
        if(map1.Keys.Count != map2.Keys.Count)
            return false;

        foreach(char key in map1.Keys)
        {
            if(!map2.ContainsKey(key))
                return false;
            if(map1[key] != map2[key])
                return false;
        }
        return true;
    }
}
