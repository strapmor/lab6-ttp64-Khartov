using System.Collections;

namespace MyCollections
{
    public class MyStack<T> : IEnumerable<T>
    {
        private MyArrayList<T> _data;
        public int Count => _data.Count;

        public MyStack()
        {
            _data = new MyArrayList<T>();
        }

        public void Push(T item)
        {
            _data.Add(item);
        }

        public T Peek()
        {
            return _data[_data.Count - 1];
        }

        public T Pop()
        {
            if (_data.Count == 0)
                throw new InvalidOperationException();

            T item = Peek();
            _data.RemoveAt(_data.Count - 1);
            return item;
        }

        public void Print()
        {
            Console.WriteLine($"[{string.Join(", ", _data)}]");
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = _data.Count - 1; i >= 0; i--)
            {
                yield return _data[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
