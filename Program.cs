namespace MP_KT9_2025;

public static class MainLogic
{
    private static void TestStack()
    {
        var stack = new Stack<int>();

        stack.Add(300);
        stack.Add(200);
        stack.Add(199);
        stack.Add(300);
        stack.Add(400);
        stack.Pop();
        stack.Pop();
        Console.WriteLine($"max: {stack.GetMax()}");
        stack.Pop();
        stack.Pop();
        stack.Pop();

        // 0
        stack.Pop();
    }

    public static void RunLogic()
    {
        TestStack();
        Console.Write(Environment.NewLine);
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
