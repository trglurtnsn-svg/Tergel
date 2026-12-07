using System;

namespace TrafficSim.DataStructures
{
    /// Дугуй массивт (circular array) суурилсан FIFO дараалал.
    public class CircularQueue<T>
    {
        private readonly T[] data;
        private int head;
        private int count;

        public CircularQueue(int capacity)
        {
            if (capacity <= 0) throw new ArgumentException("capacity must be > 0");
            data = new T[capacity];
        }

        public int Count { get { return count; } }
        public int Capacity { get { return data.Length; } }
        public bool IsEmpty { get { return count == 0; } }
        public bool IsFull { get { return count == data.Length; } }

        public bool Enqueue(T item)
        {
            if (IsFull) return false;
            data[(head + count) % data.Length] = item;
            count++;
            return true;
        }

        public T Dequeue()
        {
            if (IsEmpty) throw new InvalidOperationException("Queue is empty");
            T item = data[head];
            data[head] = default(T);
            head = (head + 1) % data.Length;
            count--;
            return item;
        }

        public bool TryDequeue(out T item)
        {
            if (IsEmpty) { item = default(T); return false; }
            item = Dequeue();
            return true;
        }

        public T Peek()
        {
            if (IsEmpty) throw new InvalidOperationException("Queue is empty");
            return data[head];
        }

        public T ElementAt(int index)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException("index");
            return data[(head + index) % data.Length];
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < count; i++)
                if (object.Equals(data[(head + i) % data.Length], item)) return i;
            return -1;
        }

        public bool Contains(T item) { return IndexOf(item) >= 0; }

        public void Clear()
        {
            for (int i = 0; i < count; i++) data[(head + i) % data.Length] = default(T);
            head = 0;
            count = 0;
        }
    }
}