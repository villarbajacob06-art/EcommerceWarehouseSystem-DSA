using System;

namespace WarehouseLogistics.DataStructures
{
    public class CustomQueue<T>
    {
        private class QueueNode
        {
            public T Data { get; set; }
            public QueueNode? Next { get; set; }

            public QueueNode(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private QueueNode? _front;
        private QueueNode? _rear;
        private int _count;

        public int Count => _count;
        public bool IsEmpty => _front == null;

        public CustomQueue()
        {
            _front = null;
            _rear = null;
            _count = 0;
        }

        // O(1) Time | O(1) Space
        public void Enqueue(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot enqueue null item.");

            QueueNode newNode = new QueueNode(item);
            if (_rear == null)
            {
                _front = _rear = newNode;
            }
            else
            {
                _rear.Next = newNode;
                _rear = newNode;
            }
            _count++;
        }

        // O(1) Time | O(1) Space
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue Underflow: Standard packaging line is empty.");

            T data = _front!.Data;
            _front = _front.Next;

            if (_front == null)
                _rear = null;

            _count--;
            return data;
        }

        // O(1) Time | O(1) Space
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Queue is empty.");

            return _front!.Data;
        }

        // Iterative display
        public void DisplayAll()
        {
            if (IsEmpty)
            {
                Console.WriteLine("  [No standard orders waiting in line]");
                return;
            }

            QueueNode? current = _front;
            int index = 1;
            while (current != null)
            {
                Console.WriteLine($"  {index}. {current.Data}");
                current = current.Next;
                index++;
            }
        }
    }
}