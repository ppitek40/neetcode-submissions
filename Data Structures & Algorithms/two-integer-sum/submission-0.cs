public class Solution {
    public int[] TwoSum(int[] nums, int target) {
Dictionary<int, int> seen = new Dictionary<int, int>();
  for (int i = 0; i < nums.Length; i++)
  {
    var diff = target - nums[i];
    if (seen.TryGetValue(diff, out var value))
      return [value, i];
    seen[nums[i]] = i;
  }
  return [0,0];
    }
}
