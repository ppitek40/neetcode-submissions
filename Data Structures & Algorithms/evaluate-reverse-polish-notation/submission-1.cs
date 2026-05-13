public class Solution {
    public int EvalRPN(string[] tokens) {
        var stack = new Stack<string>();
        foreach (var token in tokens)
            if (token == "+")
                stack.Push((int.Parse(stack.Pop()) + int.Parse(stack.Pop())).ToString());
            else if (token == "-")
            {
                var first = stack.Pop();
                stack.Push((int.Parse(stack.Pop()) - int.Parse(first)).ToString());
            }
            else if (token == "*")
                stack.Push((int.Parse(stack.Pop()) * int.Parse(stack.Pop())).ToString());
            else if (token == "/")
            {
             var first = stack.Pop();
                stack.Push((int.Parse(stack.Pop()) / int.Parse(first)).ToString());
            }
            else
                stack.Push(token);
        return int.Parse(stack.Pop());
    }
}
