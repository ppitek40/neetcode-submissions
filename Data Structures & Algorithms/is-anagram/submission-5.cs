public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length)
            return false;

        Dictionary<char, int> dic = new Dictionary<char, int>();
        foreach(var c in s){
            if (!dic.TryAdd(c, 1))
                dic[c] += 1;
        }

        foreach(var c in t){
            if (!dic.TryGetValue(c, out var value))
                return false;
            
            if (value == 0)
                return false;

            value--;

            if (value == 0)
                dic.Remove(c);
            else
                dic[c] = value;
        }     

        return dic.Count == 0; 
    }
}
