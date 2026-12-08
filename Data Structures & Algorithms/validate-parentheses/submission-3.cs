public class Solution {
    public bool IsValid(string s) {
        Stack<char> stack = new Stack<char>();

        foreach(char c in s)
        {
            if(c == '(' || c == '{' || c == '[')
                stack.Push(c);
            else
            {
                if(stack.Count > 0)
                {
                    char tos = stack.Peek();
                    if(tos == '(' && c ==')' || tos == '{' && c == '}' || tos == '[' && c == ']')
                        stack.Pop();
                    else
                        return false;
                }
                else
                    return false;
            }
        }
        if(stack.Count == 0)
            return true;
        return false;
    }
}
