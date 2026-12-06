using System;

namespace WarehouseLogistics.DataStructures
{
    // Custom Node class kept private/internal to enforce encapsulation
    public class CustomStack<T>
    {
        private class StackNode
        {
            public T Data { get; set; }
            public StackNode? Next { get; set; }

            public StackNode(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private StackNode? _top;
        private int _count;

        public int Count => _count;
        public bool IsEmpty => _top == null;

        public CustomStack()
        {
            _top = null;
            _count = 0;
        }

        // O(1) Time | O(1) Space
        public void Push(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot push null item onto stack.");

            StackNode newNode = new StackNode(item);
            newNode.Next = _top;
            _top = newNode;
            _count++;
        }

        // O(1) Time | O(1) Space
        public T Pop()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack Underflow: The loading dock stack is empty.");

            T data = _top!.Data;
            _top = _top.Next;
            _count--;
            return data;
        }

        // O(1) Time | O(1) Space
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Stack is empty: Nothing to peek.");

            return _top!.Data;
        }

        // Iterative traversal to display items from top to bottom
        public void DisplayAll()
        {
            if (IsEmpty)
            {
                Console.WriteLine("  [Empty]");
                return;
            }

            StackNode? current = _top;
            int position = _count;
            while (current != null)
            {
                Console.WriteLine($"  Slot #{position}: {current.Data}");
                current = current.Next;
                position--;
            }
        }
    }
}