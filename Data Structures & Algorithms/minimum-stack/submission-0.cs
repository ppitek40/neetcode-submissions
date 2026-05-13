public class MinStack {
    private readonly Stack<int> valStack = new();
    private readonly Stack<int> minStack = new();

    public MinStack() {
        
    }
    
    public void Push(int x)
    {
        valStack.Push(x);
        minStack.Push(minStack.Count == 0 ? x : Math.Min(minStack.Peek(), x));
    }

    public void Pop()
    {
        valStack.Pop();
        minStack.Pop();
    }

    public int Top() => valStack.Peek();

    public int GetMin() => minStack.Peek();
}
