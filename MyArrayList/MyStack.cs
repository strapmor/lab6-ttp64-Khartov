using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            T item = Peek();
            _data.RemoveAt(_data.Count - 1);
            return item;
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
