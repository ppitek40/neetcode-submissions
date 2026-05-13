public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var dict = new Dictionary<int, int>();
    foreach (var num in nums)
        dict[num] = dict.GetValueOrDefault(num, 0) + 1;
                    
    List<int>[] arr = new List<int>[nums.Length + 1];
    foreach (var key in dict.Keys)
    {
        arr[dict[key]] ??= new List<int>();
        arr[dict[key]].Add(key);
    }

    var output = new int[k];
    for (var i = arr.Length - 1; k != 0 || i >= 0; i--)
    {
        if (arr[i] == null)
            continue;
        foreach (var val in arr[i])
        {
            if (k == 0) break;
            output[--k] = val;
        }
    }
    
    return output;
    }
}
