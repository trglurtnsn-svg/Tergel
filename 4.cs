using System;

namespace TrafficSim.DataStructures
{
    public class BinarySearchTree<TValue>
    {
        private class Node
        {
            public long Key;
            public TValue Value;
            public Node Left;
            public Node Right;
            public Node(long key, TValue value) { Key = key; Value = value; }
        }

        private Node root;
        private int count;

        public int Count { get { return count; } }
        public bool IsEmpty { get { return count == 0; } }

        /// Шинэ түлхүүр бол true. Давхардсан бол утгыг шинэчилж false буцаана.
        public bool Insert(long key, TValue value)
        {
            if (root == null)
            {
                root = new Node(key, value);
                count = 1;
                return true;
            }
            Node cur = root;
            while (true)
            {
                if (key == cur.Key) { cur.Value = value; return false; }
                if (key < cur.Key)
                {
                    if (cur.Left == null) { cur.Left = new Node(key, value); count++; return true; }
                    cur = cur.Left;
                }
                else
                {
                    if (cur.Right == null) { cur.Right = new Node(key, value); count++; return true; }
                    cur = cur.Right;
                }
            }
        }

        public bool TryFind(long key, out TValue value)
        {
            Node cur = root;
            while (cur != null)
            {
                if (key == cur.Key) { value = cur.Value; return true; }
                cur = (key < cur.Key) ? cur.Left : cur.Right;
            }
            value = default(TValue);
            return false;
        }

        public bool Contains(long key)
        {
            TValue tmp;
            return TryFind(key, out tmp);
        }

        public bool Delete(long key)
        {
            bool removed = false;
            root = Delete(root, key, ref removed);
            if (removed) count--;
            return removed;
        }

        private static Node Delete(Node n, long key, ref bool removed)
        {
            if (n == null) return null;
            if (key < n.Key) n.Left = Delete(n.Left, key, ref removed);
            else if (key > n.Key) n.Right = Delete(n.Right, key, ref removed);
            else
            {
                removed = true;
                if (n.Left == null) return n.Right;
                if (n.Right == null) return n.Left;
                Node s = n.Right;
                while (s.Left != null) s = s.Left;
                n.Key = s.Key;
                n.Value = s.Value;
                bool ignore = false;
                n.Right = Delete(n.Right, s.Key, ref ignore);
            }
            return n;
        }

        public bool TryMin(out long key, out TValue value)
        {
            if (root == null) { key = 0; value = default(TValue); return false; }
            Node cur = root;
            while (cur.Left != null) cur = cur.Left;
            key = cur.Key;
            value = cur.Value;
            return true;
        }

        public bool TryMax(out long key, out TValue value)
        {
            if (root == null) { key = 0; value = default(TValue); return false; }
            Node cur = root;
            while (cur.Right != null) cur = cur.Right;
            key = cur.Key;
            value = cur.Value;
            return true;
        }

        public int Height() { return Height(root); }

        private static int Height(Node n)
        {
            if (n == null) return 0;
            int l = Height(n.Left);
            int r = Height(n.Right);
            return 1 + (l > r ? l : r);
        }

        public long[] KeysInOrder()
        {
            long[] keys = new long[count];
            TValue[] vals = new TValue[count];
            int i = 0;
            InOrder(root, keys, vals, ref i);
            return keys;
        }

        public TValue[] ValuesInOrder()
        {
            long[] keys = new long[count];
            TValue[] vals = new TValue[count];
            int i = 0;
            InOrder(root, keys, vals, ref i);
            return vals;
        }

        private static void InOrder(Node n, long[] keys, TValue[] vals, ref int i)
        {
            if (n == null) return;
            InOrder(n.Left, keys, vals, ref i);
            keys[i] = n.Key;
            vals[i] = n.Value;
            i++;
            InOrder(n.Right, keys, vals, ref i);
        }
    }
}