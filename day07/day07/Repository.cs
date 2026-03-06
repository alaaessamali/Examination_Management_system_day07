using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class Repository<T> where T : ICloneable, IComparable<T>
    {
        private T[] items;
        private int count;

        public int Count => count;

        public Repository()
        {
            items = new T[2];
            count = 0;
        }

        public void Add(T item)
        {
            if (count == items.Length)
            {
                T[] newArray = new T[items.Length * 2];
                for (int i = 0; i < items.Length; i++)
                    newArray[i] = items[i];
                items = newArray;
            }

            items[count] = item;
            count++;
        }

        public void Remove(T item)
        {
            int index = -1;
            for (int i = 0; i < count; i++)
            {
                if (items[i].Equals(item))
                {
                    index = i;
                    break;
                }
            }

            if (index == -1) return;

            for (int i = index; i < count - 1; i++)
                items[i] = items[i + 1];

            items[count - 1] = default(T);
            count--;
        }

        public void Sort()
        {
            Array.Sort(items, 0, count);
        }

        public T[] GetAll()
        {
            T[] result = new T[count];
            for (int i = 0; i < count; i++)
                result[i] = (T)items[i].Clone();

            return result;
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException();

                return items[index];
            }
        }
    }
}
