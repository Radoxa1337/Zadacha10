using System;

namespace MyVectorProg
{
    public class MyVector<T>
    {
        private T[] elementData;
        private int elementCount;
        private int capacityIncrement;

        public MyVector(int initialCapacity, int capacityIncrement)
        {
            if (initialCapacity < 0) throw new ArgumentOutOfRangeException(nameof(initialCapacity));
            this.elementData = new T[initialCapacity];
            this.elementCount = 0;
            this.capacityIncrement = capacityIncrement;
        }

        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }

        public MyVector() : this(10, 0) { }

        public MyVector(T[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            elementData = new T[a.Length];
            Array.Copy(a, elementData, a.Length);
            elementCount = a.Length;
            capacityIncrement = 0;
        }

        private void EnsureCapacity()
        {
            if (elementCount >= elementData.Length)
            {
                int newCapacity = (capacityIncrement > 0)
                    ? elementData.Length + capacityIncrement
                    : elementData.Length * 2;
                if (newCapacity == 0) newCapacity = 1;
                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, elementCount);
                elementData = newArray;
            }
        }

        public void Add(T e)
        {
            EnsureCapacity();
            elementData[elementCount++] = e;
        }

        public void AddAll(T[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            foreach (T item in a)
                Add(item);
        }

        public void Clear()
        {
            elementCount = 0;
            elementData = new T[10];
        }

        public bool Contains(object o)
        {
            return IndexOf(o) != -1;
        }

        public bool ContainsAll(T[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            foreach (T item in a)
                if (!Contains(item)) return false;
            return true;
        }

        public bool IsEmpty()
        {
            return elementCount == 0;
        }

        public bool Remove(object o)
        {
            int index = IndexOf(o);
            if (index == -1) return false;
            Remove(index);
            return true;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            foreach (T item in a)
                Remove(item);
        }

        public void RetainAll(T[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            System.Collections.Generic.HashSet<T> set = new System.Collections.Generic.HashSet<T>(a);
            int newSize = 0;
            for (int i = 0; i < elementCount; i++)
            {
                if (set.Contains(elementData[i]))
                    elementData[newSize++] = elementData[i];
            }
            elementCount = newSize;
        }

        public int Size()
        {
            return elementCount;
        }

        public object[] ToArray()
        {
            object[] result = new object[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null || a.Length < elementCount)
            {
                T[] result = new T[elementCount];
                Array.Copy(elementData, result, elementCount);
                return result;
            }
            else
            {
                Array.Copy(elementData, a, elementCount);
                if (a.Length > elementCount)
                    a[elementCount] = default;
                return a;
            }
        }

        public void Add(int index, T e)
        {
            if (index < 0 || index > elementCount) throw new ArgumentOutOfRangeException(nameof(index));
            EnsureCapacity();
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
            elementData[index] = e;
            elementCount++;
        }

        public void AddAll(int index, T[] a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (index < 0 || index > elementCount) throw new ArgumentOutOfRangeException(nameof(index));
            foreach (T item in a)
            {
                Add(index++, item);
            }
        }

        public T Get(int index)
        {
            if (index < 0 || index >= elementCount) throw new ArgumentOutOfRangeException(nameof(index));
            return elementData[index];
        }

        public int IndexOf(object o)
        {
            if (o == null)
            {
                for (int i = 0; i < elementCount; i++)
                    if (elementData[i] == null) return i;
            }
            else
            {
                for (int i = 0; i < elementCount; i++)
                    if (o.Equals(elementData[i])) return i;
            }
            return -1;
        }

        public int LastIndexOf(object o)
        {
            if (o == null)
            {
                for (int i = elementCount - 1; i >= 0; i--)
                    if (elementData[i] == null) return i;
            }
            else
            {
                for (int i = elementCount - 1; i >= 0; i--)
                    if (o.Equals(elementData[i])) return i;
            }
            return -1;
        }

        public T Remove(int index)
        {
            if (index < 0 || index >= elementCount) throw new ArgumentOutOfRangeException(nameof(index));
            T oldValue = elementData[index];
            Array.Copy(elementData, index + 1, elementData, index, elementCount - index - 1);
            elementCount--;
            return oldValue;
        }

        public T Set(int index, T e)
        {
            if (index < 0 || index >= elementCount) throw new ArgumentOutOfRangeException(nameof(index));
            T oldValue = elementData[index];
            elementData[index] = e;
            return oldValue;
        }

        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > elementCount || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException();
            int length = toIndex - fromIndex;
            T[] subArray = new T[length];
            Array.Copy(elementData, fromIndex, subArray, 0, length);
            return new MyVector<T>(subArray);
        }

        public T FirstElement()
        {
            if (IsEmpty()) throw new InvalidOperationException("Вектор пуст");
            return elementData[0];
        }

        public T LastElement()
        {
            if (IsEmpty()) throw new InvalidOperationException("Вектор пуст");
            return elementData[elementCount - 1];
        }

        public void RemoveElementAt(int pos)
        {
            Remove(pos);
        }

        public void RemoveRange(int begin, int end)
        {
            if (begin < 0 || end > elementCount || begin > end)
                throw new ArgumentOutOfRangeException();
            int length = end - begin;
            Array.Copy(elementData, end, elementData, begin, elementCount - end);
            elementCount -= length;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MyVector<int> vec = new MyVector<int>(2, 3);
            vec.Add(10);
            vec.Add(20);
            vec.Add(30);

            Console.WriteLine("Размер: " + vec.Size());
            Console.WriteLine("Первый элемент: " + vec.FirstElement());
            Console.WriteLine("Последний элемент: " + vec.LastElement());

            vec.RemoveElementAt(1);

            object[] arr = vec.ToArray();
            Console.Write("После удаления: ");
            for (int i = 0; i < arr.Length; i++)
            {
                if (i > 0) Console.Write(", ");
                Console.Write(arr[i]);
            }
            Console.WriteLine();
        }
    }
}