using System.Collections;

namespace MyCollections
{
    public class MyArrayList<T> : IEnumerable<T>
    {
        private T[] _data;
        private int _count;
        private int defaultCapacity = 4;
        public int Count => _count;
        public int Capacity => _data.Length;
        public T this[int index]
        {
            get
            {
                CheckIndexForAccess(index);
                return _data[index];
            }
            set
            {
                CheckIndexForAccess(index);
                _data[index] = value;
            }
        }

        public MyArrayList()
        {
            this._data = new T[defaultCapacity];
            this._count = 0;
        }

        public MyArrayList(int capacity)
        {
            if( capacity < 0 ) throw new ArgumentOutOfRangeException(nameof(capacity), "Нельзя создать массив отрицательной длины!");
            this._data = new T[capacity];
            this._count = 0;
        }

        public void Add(T value)
        {
            if (this._count == this.Capacity)
            {
                Grow();
            }

            _data[_count] = value;
            _count++;
        }

        public void Remove(T item)
        {
            int index = IndexOf(item);
            if (index >= 0)
            {
                RemoveAt(index);
            }
        }

        public void RemoveAt(int index)
        {
            CheckIndexForAccess(index);
            _count--;

            if (index < _count)
            {
                Array.Copy(_data, index + 1, _data, index, _count - index);
            }

            _data[_count] = default!;
        }

        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Индекс находится вне границ списка.");
            }

            if (_count == Capacity)
            {
                Grow();
            }

            if (index < _count)
            {
                Array.Copy(_data, index, _data, index + 1, _count - index);
            }

            _data[index] = item;
            _count++;
        }

        public void Clear()
        {
            for (int i = 0; i < this._count; i++)
            {
                this._data[i] = default;
            }
        }

        public int IndexOf(T item)
        {
            return Array.IndexOf(_data, item, 0, this.Capacity);
        }

        private void Grow()
        {
            Console.WriteLine("Вызван Grow!");
            int newCapacity = Capacity == 0 ? defaultCapacity : Capacity * 2;
            Array.Resize(ref _data, newCapacity);
        }

        private void CheckIndexForAccess(int index)
        {
            if (index < 0 || index >= this._count)
            {
                throw new IndexOutOfRangeException("Индекс находится вне границ списка.");
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < _count; i++)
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
