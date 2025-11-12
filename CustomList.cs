using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomListTask
{
    public class CustomList<T>
    {
        private T[] _items;
        private int _count;


        public CustomList()
        {

            _items = new T[8];
            _count = 0;
        }
        public int Count => _count;
        public int Capacity => _items.Length;


        //public void Resize()
        //{
        //    _capacity *= 2;
        //    T[] newArray=new T[_capacity];
        //    for(int i=0; i<_count;i++)
        //        newArray[i]=_items[i];
        //    _items= newArray;
        //}


        public void Add(T item)
        {
            if (_count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }
            _items[_count] = item;
            _count++;
        }
        public void AddRange(IEnumerable<T> collection)
        {
            foreach (T item in collection)
                Add(item);
        }
        public void Insert(int index, T item)
        {
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException();
            if (_count == _items.Length)
                Array.Resize(ref _items, _items.Length * 2);
            for (int i = _count; i > index; i--)
                _items[i] = _items[i - 1];
            _items[index] = item;
            _count++;
        }
        public void RemoveAt(int index)
        {
            if (index < 0 || index > _count)
                throw new ArgumentOutOfRangeException();
            for (int i = index; i < _count - 1; i++)
                _items[i] = _items[i + 1];
            _count--;
        }
        public bool Remove(T item)
        {
            for (int i = 0; i < _count; i++)
            {
                if (Equals(_items[i], item))
                {
                    RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
        public void Clear()
        {
            _items = new T[8];
            _count = 0;
        }
        public T this[int index]
        {
            get
            {
                if(index< 0 || index >= _count)
                    throw new ArgumentOutOfRangeException();
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new ArgumentOutOfRangeException();
                _items[index] = value;
            }

        }






 }  } 
