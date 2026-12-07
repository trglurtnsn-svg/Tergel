using System;

namespace TrafficSim.DataStructures
{
    public class SinglyLinkedList<T>
    {
        public class Node
        {
            public T Value;
            public Node Next;
            public Node(T value) { Value = value; }
        }

        private Node head;
        private Node tail;
        private int count;

        public Node Head { get { return head; } }
        public int Count { get { return count; } }
        public bool IsEmpty { get { return count == 0; } }

        public void AddFirst(T value)
        {
            Node n = new Node(value);
            n.Next = head;
            head = n;
            if (tail == null) tail = n;
            count++;
        }

        public void AddLast(T value)
        {
            Node n = new Node(value);
            if (tail == null) { head = n; tail = n; }
            else { tail.Next = n; tail = n; }
            count++;
        }

        public T RemoveFirst()
        {
            if (head == null) throw new InvalidOperationException("List is empty");
            T value = head.Value;
            head = head.Next;
            if (head == null) tail = null;
            count--;
            return value;
        }

        public bool Remove(T value)
        {
            Node prev = null;
            Node cur = head;
            while (cur != null)
            {
                if (object.Equals(cur.Value, value))
                {
                    if (prev == null) head = cur.Next;
                    else prev.Next = cur.Next;
                    if (cur == tail) tail = prev;
                    count--;
                    return true;
                }
                prev = cur;
                cur = cur.Next;
            }
            return false;
        }

        public int IndexOf(T value)
        {
            int i = 0;
            for (Node cur = head; cur != null; cur = cur.Next, i++)
                if (object.Equals(cur.Value, value)) return i;
            return -1;
        }

        public bool Contains(T value) { return IndexOf(value) >= 0; }

        public T GetAt(int index)
        {
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException("index");
            Node cur = head;
            for (int i = 0; i < index; i++) cur = cur.Next;
            return cur.Value;
        }

        public T[] ToArray()
        {
            T[] result = new T[count];
            int i = 0;
            for (Node cur = head; cur != null; cur = cur.Next) result[i++] = cur.Value;
            return result;
        }

        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }

        /// Merge sort (тогтвортой). O(n log n)
        public void Sort(Comparison<T> cmp)
        {
            head = MergeSort(head, cmp);
            tail = head;
            while (tail != null && tail.Next != null) tail = tail.Next;
        }

        private static Node MergeSort(Node h, Comparison<T> cmp)
        {
            if (h == null || h.Next == null) return h;
            Node slow = h;
            Node fast = h.Next;
            while (fast != null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }
            Node second = slow.Next;
            slow.Next = null;
            return Merge(MergeSort(h, cmp), MergeSort(second, cmp), cmp);
        }

        private static Node Merge(Node a, Node b, Comparison<T> cmp)
        {
            Node dummy = new Node(default(T));
            Node t = dummy;
            while (a != null && b != null)
            {
                if (cmp(a.Value, b.Value) <= 0) { t.Next = a; a = a.Next; }
                else { t.Next = b; b = b.Next; }
                t = t.Next;
            }
            t.Next = (a != null) ? a : b;
            return dummy.Next;
        }
    }
}