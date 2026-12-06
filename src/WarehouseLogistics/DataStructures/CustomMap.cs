using System;

namespace WarehouseLogistics.DataStructures
{
    public class CustomMap<TKey, TValue> where TKey : IEquatable<TKey>
    {
        private class EntryNode
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }
            public EntryNode? Next { get; set; }

            public EntryNode(TKey key, TValue value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private EntryNode?[] _buckets;
        private int _capacity;
        private int _count;

        public int Count => _count;

        public CustomMap(int capacity = 16)
        {
            _capacity = capacity;
            _buckets = new EntryNode?[_capacity];
            _count = 0;
        }

        // Custom polynomial rolling hash function
        private int GetBucketIndex(TKey key)
        {
            string keyStr = key.ToString() ?? string.Empty;
            int hash = 7;
            for (int i = 0; i < keyStr.Length; i++)
            {
                hash = (hash * 31 + keyStr[i]) & 0x7FFFFFFF;
            }
            return hash % _capacity;
        }

        // O(1) Average | O(n) Worst-Case (Collision Chain)
        public void Put(TKey key, TValue value)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key), "Map key cannot be null.");

            int index = GetBucketIndex(key);
            EntryNode? current = _buckets[index];

            // Check if key already exists in collision chain -> Update value
            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    current.Value = value;
                    return;
                }
                current = current.Next;
            }

            // Explicit Collision Handling: Prepend new node to bucket's linked list
            EntryNode newNode = new EntryNode(key, value);
            newNode.Next = _buckets[index];
            _buckets[index] = newNode;
            _count++;
        }

        // O(1) Average | O(n) Worst-Case
        public TValue Get(TKey key)
        {
            if (key == null)
                throw new ArgumentNullException(nameof(key));

            int index = GetBucketIndex(key);
            EntryNode? current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return current.Value;
                current = current.Next;
            }

            throw new InvalidOperationException($"Key '{key}' not found in Map.");
        }

        public bool ContainsKey(TKey key)
        {
            if (key == null) return false;
            int index = GetBucketIndex(key);
            EntryNode? current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                    return true;
                current = current.Next;
            }
            return false;
        }

        public bool Remove(TKey key)
        {
            if (key == null) return false;

            int index = GetBucketIndex(key);
            EntryNode? current = _buckets[index];
            EntryNode? previous = null;

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    if (previous == null)
                        _buckets[index] = current.Next;
                    else
                        previous.Next = current.Next;

                    _count--;
                    return true;
                }
                previous = current;
                current = current.Next;
            }
            return false;
        }

        public void DisplayBucketDistribution()
        {
            Console.WriteLine("  --- Hash Map Bucket & Collision Status ---");
            for (int i = 0; i < _capacity; i++)
            {
                EntryNode? current = _buckets[i];
                if (current != null)
                {
                    Console.Write($"  Bucket[{i}]: ");
                    while (current != null)
                    {
                        Console.Write($"[{current.Key} -> {current.Value}]");
                        if (current.Next != null) Console.Write(" -> (COLLISION CHAIN) -> ");
                        current = current.Next;
                    }
                    Console.WriteLine();
                }
            }
        }
    }
}