public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> list = new Dictionary<string, List<string>>();
        foreach (var x in strs){
            var sorted = string.Concat(x.OrderBy(y => y));
            if (list.ContainsKey(sorted)) 
               list[sorted].Add(x);
            else
                list[sorted] = new List<string> { x };
        }

    return list.Values.ToList();
    }
}
