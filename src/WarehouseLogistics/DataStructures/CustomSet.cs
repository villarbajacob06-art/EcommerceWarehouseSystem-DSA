using System;

namespace WarehouseLogistics.DataStructures
{
    public class CustomSet<T> where T : IEquatable<T>
    {
        private T[] _elements;
        private int _count;

        public int Count => _count;

        public CustomSet(int initialCapacity = 16)
        {
            _elements = new T[initialCapacity];
            _count = 0;
        }

        // O(n) Time
        public bool Contains(T item)
        {
            if (item == null) return false;
            for (int i = 0; i < _count; i++)
            {
                if (_elements[i].Equals(item))
                    return true;
            }
            return false;
        }

        // O(n) Time - Enforces uniqueness
        public bool Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (Contains(item))
                return false; // Duplicate rejected

            if (_count == _elements.Length)
                Resize();

            _elements[_count] = item;
            _count++;
            return true;
        }

        // O(n) Time
        public bool Remove(T item)
        {
            if (item == null) return false;

            for (int i = 0; i < _count; i++)
            {
                if (_elements[i].Equals(item))
                {
                    _elements[i] = _elements[_count - 1];
                    _elements[_count - 1] = default!;
                    _count--;
                    return true;
                }
            }
            return false;
        }

        // Set Operation 1: Union (A ∪ B) - O(n * m)
        public CustomSet<T> Union(CustomSet<T> otherSet)
        {
            if (otherSet == null) throw new ArgumentNullException(nameof(otherSet));

            CustomSet<T> result = new CustomSet<T>(_count + otherSet._count);
            for (int i = 0; i < _count; i++)
                result.Add(_elements[i]);

            for (int i = 0; i < otherSet._count; i++)
                result.Add(otherSet._elements[i]);

            return result;
        }

        // Set Operation 2: Intersection (A ∩ B) - O(n * m)
        public CustomSet<T> Intersection(CustomSet<T> otherSet)
        {
            if (otherSet == null) throw new ArgumentNullException(nameof(otherSet));

            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < _count; i++)
            {
                if (otherSet.Contains(_elements[i]))
                    result.Add(_elements[i]);
            }
            return result;
        }

        // Set Operation 3: Difference (A - B) - O(n * m)
        public CustomSet<T> Difference(CustomSet<T> otherSet)
        {
            if (otherSet == null) throw new ArgumentNullException(nameof(otherSet));

            CustomSet<T> result = new CustomSet<T>();
            for (int i = 0; i < _count; i++)
            {
                if (!otherSet.Contains(_elements[i]))
                    result.Add(_elements[i]);
            }
            return result;
        }

        private void Resize()
        {
            T[] newArray = new T[_elements.Length * 2];
            for (int i = 0; i < _count; i++)
                newArray[i] = _elements[i];
            _elements = newArray;
        }

        public void DisplayAll()
        {
            if (_count == 0)
            {
                Console.WriteLine("  [Empty Set]");
                return;
            }

            Console.Write("  { ");
            for (int i = 0; i < _count; i++)
            {
                Console.Write(_elements[i] + (i < _count - 1 ? ", " : ""));
            }
            Console.WriteLine(" }");
        }
    }
}