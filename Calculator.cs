using System.Numerics;

namespace MP_KT9_2025;

public class Calculator<T> where T : IAdditionOperators<T, T, T>, new()
{
    public T Add(T val, T other)
    {
        return val + other;
    }

    public T Zero()
    {
        return new T();
    }
}
