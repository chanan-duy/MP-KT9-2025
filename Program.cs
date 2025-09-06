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

    private static void TestPair()
    {
        const string s1 = "s1";
        const string s2 = "s2";

        var pair = new Pair<string>(s1, s2);

        Console.WriteLine($"pair: {pair.First} {pair.Second}");

        pair.Swap();

        Console.WriteLine($"pair after swap: {pair.First} {pair.Second}");
    }

    public static void RunLogic()
    {
        TestStack();
        Console.Write(Environment.NewLine);
        TestPair();
    }
}

public static class Program
{
    public static void Main(string[] _)
    {
        MainLogic.RunLogic();
    }
}
