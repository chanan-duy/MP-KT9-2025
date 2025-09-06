namespace MP_KT9_2025;

public class Stack<T> where T : IComparable<T>
{
    private readonly List<T> _list = [];
    private readonly List<T> _listMax = [];

    public void Add(T val)
    {
        _list.Add(val);

        if (_listMax.Count == 0 || val.CompareTo(_listMax.Last()) >= 0)
        {
            _listMax.Add(val);
        }
    }

    public T? Pop()
    {
        if (_list.Count == 0)
        {
            return default;
        }

        var last = _list.Last();

        _list.RemoveAt(_list.Count - 1);

        if (_listMax.Count != 0 && last.CompareTo(_listMax.Last()) == 0)
        {
            _listMax.RemoveAt(_listMax.Count - 1);
        }

        return last;
    }

    public T? GetMax()
    {
        return _listMax.Count == 0 ? default : _listMax.Last();
    }
}
