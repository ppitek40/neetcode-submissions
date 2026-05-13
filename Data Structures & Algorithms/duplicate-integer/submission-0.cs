public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> memory = new HashSet<int>();
        foreach (var num in nums)
        {
            if (!memory.Add(num))
                return true;
        }
        return false;
    }
}