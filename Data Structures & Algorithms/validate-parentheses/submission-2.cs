public class Solution {
    public bool IsValid(string s) {
        if (string.IsNullOrEmpty(s)) return true;

        var stack = new Stack<char>();
        if (s.Length % 2 != 0) return false;

        foreach (var c in s)
            if (c == '(' || c == '[' || c == '{')
            {
                stack.Push(c);
            }
            else
            {
                if (stack.Count == 0) return false;
                var stackC = stack.Pop();
                if (c == ')' && stackC != '(') return false;
                if (c == ']' && stackC != '[') return false;
                if (c == '}' && stackC != '{') return false;
            }

        return stack.Count == 0;
    }
}
