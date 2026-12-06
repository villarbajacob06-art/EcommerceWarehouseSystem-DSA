using System;

namespace WarehouseLogistics.DataStructures
{
    public class CustomPriorityQueue<T>
    {
        private struct HeapNode
        {
            public T Item;
            public int Priority;

            public HeapNode(T item, int priority)
            {
                Item = item;
                Priority = priority;
            }
        }

        private HeapNode[] _heap;
        private int _count;

        public int Count => _count;
        public bool IsEmpty => _count == 0;

        public CustomPriorityQueue(int initialCapacity = 16)
        {
            if (initialCapacity <= 0)
                initialCapacity = 16;
            _heap = new HeapNode[initialCapacity];
            _count = 0;
        }

        // O(log n) Time | O(1) Amortized Space
        public void Enqueue(T item, int priority)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (_count == _heap.Length)
                Resize();

            _heap[_count] = new HeapNode(item, priority);
            HeapifyUp(_count);
            _count++;
        }

        // O(log n) Time | O(1) Space
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Priority Queue Underflow: No priority orders pending.");

            T rootItem = _heap[0].Item;
            _count--;
            _heap[0] = _heap[_count];
            _heap[_count] = default; // Clear reference to prevent memory leaks

            if (_count > 0)
                HeapifyDown(0);

            return rootItem;
        }

        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Priority Queue is empty.");
            return _heap[0].Item;
        }

        // Iterative HeapifyUp
        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                if (_heap[index].Priority > _heap[parentIndex].Priority)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }

        // Iterative HeapifyDown
        private void HeapifyDown(int index)
        {
            while (true)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int largest = index;

                if (leftChild < _count && _heap[leftChild].Priority > _heap[largest].Priority)
                    largest = leftChild;

                if (rightChild < _count && _heap[rightChild].Priority > _heap[largest].Priority)
                    largest = rightChild;

                if (largest != index)
                {
                    Swap(index, largest);
                    index = largest;
                }
                else
                {
                    break;
                }
            }
        }

        // Recursive alternative provided for MCO 2 benchmarking comparison
        public void RecursiveHeapifyDown(int index)
        {
            int leftChild = 2 * index + 1;
            int rightChild = 2 * index + 2;
            int largest = index;

            if (leftChild < _count && _heap[leftChild].Priority > _heap[largest].Priority)
                largest = leftChild;

            if (rightChild < _count && _heap[rightChild].Priority > _heap[largest].Priority)
                largest = rightChild;

            if (largest != index)
            {
                Swap(index, largest);
                RecursiveHeapifyDown(largest);
            }
        }

        private void Swap(int i, int j)
        {
            HeapNode temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }

        private void Resize()
        {
            HeapNode[] newArray = new HeapNode[_heap.Length * 2];
            for (int i = 0; i < _count; i++)
            {
                newArray[i] = _heap[i];
            }
            _heap = newArray;
        }

        public void DisplayAll()
        {
            if (IsEmpty)
            {
                Console.WriteLine("  [No Express/VIP orders in queue]");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine($"  Heap[{i}] (Priority {_heap[i].Priority}): {_heap[i].Item}");
            }
        }
    }
}