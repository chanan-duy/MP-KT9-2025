namespace MP_KT9_2025;

// should have been a struct ;(
public class Pair<T> where T : class
{
    public T First;
    public T Second;

    public Pair(T first, T second)
    {
        First = first;
        Second = second;
    }

    public void Swap()
    {
        (First, Second) = (Second, First);
    }
}
