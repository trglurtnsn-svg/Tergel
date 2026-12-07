using System;
using TrafficSim.DataStructures;
using TrafficSim.Engine;
using TrafficSim.Models;

namespace TrafficSim.Tests
{
    public static class TestRunner
    {
        private static int total;
        private static int failed;
        private static string section;
        private static int secPass;
        private static int secTotal;

        private static void Begin(string name)
        {
            Flush();
            section = name;
            secPass = 0;
            secTotal = 0;
            Console.WriteLine("== " + name);
        }

        private static void Flush()
        {
            if (section != null) Console.WriteLine("   -> " + secPass + "/" + secTotal + " тест тэнцсэн");
        }

        private static void Check(string name, bool ok)
        {
            total++;
            secTotal++;
            if (ok) { secPass++; Console.WriteLine("  [PASS] " + name); }
            else { failed++; Console.WriteLine("  [FAIL] " + name); }
        }

        private static bool Throws(Action a)
        {
            try { a(); }
            catch (Exception) { return true; }
            return false;
        }

        private static bool Same(int[] a, int[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        private static bool Same(long[] a, long[] b)
        {
            if (a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            return true;
        }

        public static int RunAll()
        {
            total = 0; failed = 0; section = null;
            QueueTests();
            ListTests();
            BstTests();
            SimulationTests();
            Flush();
            Console.WriteLine();
            Console.WriteLine("НИЙТ: " + (total - failed) + "/" + total + " тест тэнцсэн");
            return failed;
        }

        // ---------------- CircularQueue ----------------
        private static void QueueTests()
        {
            Begin("CircularQueue");

            CircularQueue<int> q = new CircularQueue<int>(3);
            q.Enqueue(1); q.Enqueue(2); q.Enqueue(3);
            Check("FIFO дараалал: 1,2,3", q.Dequeue() == 1 && q.Dequeue() == 2 && q.Dequeue() == 3);

            CircularQueue<int> e = new CircularQueue<int>(2);
            int tmp;
            Check("[хязгаар] хоосноос Dequeue -> exception", Throws(delegate () { e.Dequeue(); }));
            Check("[хязгаар] хоосноос TryDequeue -> false", !e.TryDequeue(out tmp));
            Check("[хязгаар] хоосноос Peek -> exception", Throws(delegate () { e.Peek(); }));

            CircularQueue<int> f = new CircularQueue<int>(2);
            bool a1 = f.Enqueue(1);
            bool a2 = f.Enqueue(2);
            bool a3 = f.Enqueue(3);
            Check("[хязгаар] дүүрсэн массивт Enqueue -> false, Count өөрчлөгдөхгүй",
                a1 && a2 && !a3 && f.IsFull && f.Count == 2);

            CircularQueue<int> w = new CircularQueue<int>(3);
            w.Enqueue(1); w.Enqueue(2); w.Enqueue(3);
            w.Dequeue(); w.Dequeue();
            w.Enqueue(4); w.Enqueue(5);
            Check("Wrap-around: 3,4,5 дарааллаар гарна", w.Dequeue() == 3 && w.Dequeue() == 4 && w.Dequeue() == 5);

            CircularQueue<int> s = new CircularQueue<int>(5);
            s.Enqueue(10); s.Enqueue(20); s.Enqueue(30);
            Check("Peek / ElementAt / IndexOf / Contains",
                s.Peek() == 10 && s.ElementAt(2) == 30 && s.IndexOf(20) == 1 && s.Contains(30));
            Check("[хязгаар] байхгүй элемент хайх -> -1 / false", s.IndexOf(99) == -1 && !s.Contains(99));
            Check("[хязгаар] ElementAt муу индекс -> exception",
                Throws(delegate () { s.ElementAt(3); }) && Throws(delegate () { s.ElementAt(-1); }));

            s.Clear();
            s.Enqueue(7);
            Check("Clear дараа дахин ашиглах боломжтой", s.Count == 1 && s.Peek() == 7);
            Check("[хязгаар] capacity <= 0 -> exception", Throws(delegate () { new CircularQueue<int>(0); }));

            CircularQueue<int> dup = new CircularQueue<int>(4);
            dup.Enqueue(5); dup.Enqueue(5);
            Check("[хязгаар] давхардсан утга: IndexOf эхнийг буцаана", dup.IndexOf(5) == 0 && dup.Count == 2);
        }

        // ---------------- SinglyLinkedList ----------------
        private static void ListTests()
        {
            Begin("SinglyLinkedList");

            SinglyLinkedList<int> l = new SinglyLinkedList<int>();
            l.AddLast(1); l.AddLast(2); l.AddFirst(0);
            Check("AddFirst / AddLast дараалал [0,1,2]", Same(l.ToArray(), new int[] { 0, 1, 2 }) && l.Count == 3);

            l.Remove(0);
            l.Remove(2);
            Check("Толгой ба сүүлийг устгах -> [1]", Same(l.ToArray(), new int[] { 1 }));

            SinglyLinkedList<int> m = new SinglyLinkedList<int>();
            m.AddLast(1); m.AddLast(2); m.AddLast(3);
            m.Remove(2);
            Check("Дундаас устгах -> [1,3]", Same(m.ToArray(), new int[] { 1, 3 }));

            Check("[хязгаар] байхгүй элемент устгах/хайх",
                !m.Remove(99) && m.IndexOf(99) == -1 && !m.Contains(99));

            SinglyLinkedList<int> empty = new SinglyLinkedList<int>();
            Check("[хязгаар] хоосноос RemoveFirst -> exception, Remove -> false",
                Throws(delegate () { empty.RemoveFirst(); }) && !empty.Remove(1));

            SinglyLinkedList<int> t = new SinglyLinkedList<int>();
            t.AddLast(1); t.AddLast(2); t.AddLast(3);
            t.Remove(3);
            t.AddLast(9);
            Check("Сүүлийг устгасны дараа tail зөв: AddLast -> [1,2,9]", Same(t.ToArray(), new int[] { 1, 2, 9 }));

            SinglyLinkedList<int> one = new SinglyLinkedList<int>();
            one.AddLast(5);
            one.RemoveFirst();
            one.AddLast(6);
            Check("[хязгаар] ганц элементийг устгаад дахин нэмэх", Same(one.ToArray(), new int[] { 6 }) && one.Count == 1);

            SinglyLinkedList<int> d = new SinglyLinkedList<int>();
            d.AddLast(5); d.AddLast(5); d.AddLast(7);
            d.Remove(5);
            Check("[хязгаар] давхардсан утга: зөвхөн эхнийг устгана -> [5,7]",
                Same(d.ToArray(), new int[] { 5, 7 }) && d.IndexOf(7) == 1);

            SinglyLinkedList<int> s = new SinglyLinkedList<int>();
            int[] src = { 5, 3, 9, 1, 3 };
            for (int i = 0; i < src.Length; i++) s.AddLast(src[i]);
            s.Sort(delegate (int a, int b) { return a.CompareTo(b); });
            bool asc = Same(s.ToArray(), new int[] { 1, 3, 3, 5, 9 });
            s.Sort(delegate (int a, int b) { return b.CompareTo(a); });
            bool desc = Same(s.ToArray(), new int[] { 9, 5, 3, 3, 1 });
            Check("Sort (merge sort): өсөх, буурах, давхардалтай", asc && desc);

            SinglyLinkedList<int> e2 = new SinglyLinkedList<int>();
            e2.Sort(delegate (int a, int b) { return a.CompareTo(b); });
            SinglyLinkedList<int> e1 = new SinglyLinkedList<int>();
            e1.AddLast(4);
            e1.Sort(delegate (int a, int b) { return a.CompareTo(b); });
            Check("[хязгаар] хоосон ба ганц элементтэй жагсаалтыг эрэмбэлэх", e2.Count == 0 && e1.Count == 1);

            s.AddLast(100);
            Check("Sort-ийн дараа tail зөв: AddLast -> төгсгөлд орно", s.GetAt(s.Count - 1) == 100);
            Check("[хязгаар] GetAt муу индекс -> exception", Throws(delegate () { s.GetAt(99); }));
        }

        // ---------------- BinarySearchTree ----------------
        private static BinarySearchTree<string> BuildTree()
        {
            BinarySearchTree<string> t = new BinarySearchTree<string>();
            long[] keys = { 50, 30, 70, 20, 40, 60, 80 };
            for (int i = 0; i < keys.Length; i++) t.Insert(keys[i], "v" + keys[i]);
            return t;
        }

        private static void BstTests()
        {
            Begin("BinarySearchTree");

            BinarySearchTree<string> t = BuildTree();
            string v;
            Check("Insert + TryFind", t.Count == 7 && t.TryFind(60, out v) && v == "v60");
            Check("[хязгаар] байхгүй түлхүүр хайх -> false", !t.TryFind(999, out v) && !t.Contains(999));

            BinarySearchTree<string> dup = new BinarySearchTree<string>();
            bool first = dup.Insert(5, "a");
            bool second = dup.Insert(5, "b");
            dup.TryFind(5, out v);
            Check("[хязгаар] давхардсан түлхүүр: false буцаана, утга шинэчлэгдэнэ, Count=1",
                first && !second && dup.Count == 1 && v == "b");

            Check("In-order = өсөх эрэмбэ",
                Same(t.KeysInOrder(), new long[] { 20, 30, 40, 50, 60, 70, 80 }));

            long k;
            Check("Min / Max", t.TryMin(out k, out v) && k == 20 && t.TryMax(out k, out v) && k == 80);

            BinarySearchTree<string> emp = new BinarySearchTree<string>();
            Check("[хязгаар] хоосон модноос Delete / Min / Max",
                !emp.Delete(1) && !emp.TryMin(out k, out v) && !emp.TryMax(out k, out v) && emp.IsEmpty);

            BinarySearchTree<string> t1 = BuildTree();
            t1.Delete(20);
            Check("Навч устгах", Same(t1.KeysInOrder(), new long[] { 30, 40, 50, 60, 70, 80 }) && t1.Count == 6);

            BinarySearchTree<string> t2 = BuildTree();
            t2.Insert(35, "v35");
            t2.Delete(40);
            Check("Нэг хүүхэдтэй зангилаа устгах", Same(t2.KeysInOrder(), new long[] { 20, 30, 35, 50, 60, 70, 80 }));

            BinarySearchTree<string> t3 = BuildTree();
            t3.Delete(50);
            Check("Хоёр хүүхэдтэй үндсийг устгах",
                Same(t3.KeysInOrder(), new long[] { 20, 30, 40, 60, 70, 80 }) && t3.Count == 6 && t3.Contains(60)
                && !t3.Contains(50));

            Check("[хязгаар] байхгүй түлхүүр устгах -> false, Count өөрчлөгдөхгүй", !t3.Delete(12345) && t3.Count == 6);

            BinarySearchTree<string> line = new BinarySearchTree<string>();
            for (int i = 1; i <= 5; i++) line.Insert(i, "x");
            BinarySearchTree<string> bal = new BinarySearchTree<string>();
            bal.Insert(2, "x"); bal.Insert(1, "x"); bal.Insert(3, "x");
            Check("Height: өсөх дарааллаар 5 (муу тохиолдол), тэнцвэртэй 3 зангилаа = 2, хоосон = 0",
                line.Height() == 5 && bal.Height() == 2 && emp.Height() == 0);

            BinarySearchTree<string> all = BuildTree();
            long[] keys = all.KeysInOrder();
            for (int i = 0; i < keys.Length; i++) all.Delete(keys[i]);
            Check("Бүх элементийг устгаад хоосон болгох", all.IsEmpty && all.Count == 0);
        }

        // ---------------- Симуляц ----------------
        private static SimConfig Quiet()
        {
            SimConfig c = new SimConfig();
            c.SetAllProbability(0.0);
            return c;
        }

        private static void SimulationTests()
        {
            Begin("Гэрэл ба Симуляц (интеграци)");

            SimConfig lc = new SimConfig();
            lc.SetAllGreen(3);
            lc.YellowTime = 2;
            TrafficLight light = new TrafficLight(lc);
            string[] expected = { "0:Green", "0:Green", "0:Green", "0:Yellow", "0:Yellow",
                                  "1:Green", "1:Green", "1:Green", "1:Yellow" };
            bool cycleOk = true;
            for (int i = 0; i < expected.Length; i++)
            {
                light.Tick();
                if (light.GreenDirection + ":" + light.Phase != expected[i]) cycleOk = false;
            }
            Check("Гэрлийн мөчлөг: ногоон 3, шар 2 алхам, дараа нь дараагийн чиглэл", cycleOk);

            SimConfig c1 = Quiet();
            c1.PassPerStep = 2;
            Simulation s1 = new Simulation(c1);
            s1.AddCarManually(0); s1.AddCarManually(0); s1.AddCarManually(0);
            s1.AddCarManually(1);
            s1.DoStep();
            Check("Зөвхөн ногоон чиглэлээс (Хойд) 2 машин нэвтэрнэ, улаан чиглэлээс нэвтрэхгүй",
                s1.Passed[0] == 2 && s1.Passed[1] == 0 && s1.Queues[0].Count == 1 && s1.Queues[1].Count == 1);

            SimConfig c0 = new SimConfig();
            c0.SetAllProbability(0.0);
            Simulation s0 = new Simulation(c0);
            s0.RunSteps(50);
            SimConfig cp = new SimConfig();
            cp.SetAllProbability(1.0);
            Simulation sp = new Simulation(cp);
            sp.RunSteps(50);
            int arrivedAll = 0;
            for (int d = 0; d < 4; d++) arrivedAll += sp.Arrived[d];
            Check("p=0 үед машин ирэхгүй, p=1 үед алхам бүр чиглэл бүрт ирнэ (4*50=200)",
                s0.TotalPassed() + s0.TotalWaiting() == 0 && arrivedAll == 200);

            SimConfig cf = new SimConfig();
            cf.SetAllProbability(1.0);
            cf.QueueCapacity = 1;
            cf.PassPerStep = 0;
            Simulation sf = new Simulation(cf);
            sf.RunSteps(5);
            Check("[хязгаар] дараалал дүүрэхэд машин буцна: Rejected[0] = 4",
                sf.Rejected[0] == 4 && sf.Queues[0].Count == 1);

            SimConfig a = new SimConfig();
            a.Seed = 42;
            a.SetAllProbability(0.3);
            Simulation x = new Simulation(a.Clone());
            Simulation y = new Simulation(a.Clone());
            x.RunSteps(100);
            y.RunSteps(100);
            bool det = Same(x.Arrived, y.Arrived) && Same(x.Passed, y.Passed);
            for (int d = 0; d < 4; d++) if (x.Queues[d].Count != y.Queues[d].Count) det = false;
            Check("Seed=42, p=0.3, 100 алхам: хоёр удаа ажиллуулахад үр дүн ижил", det);

            int[] firstPassed = (int[])x.Passed.Clone();
            x.Reset();
            x.RunSteps(100);
            Check("Reset (дахин эхлүүлэх) ижил seed-ээр ижил үр дүн гаргана", Same(firstPassed, x.Passed));

            SimConfig b = a.Clone();
            b.Seed = 7;
            Simulation z = new Simulation(b);
            z.RunSteps(100);
            Check("Өөр seed өөр үр дүн өгнө", !(Same(x.Arrived, z.Arrived) && Same(x.Passed, z.Passed)));

            SimConfig g1 = a.Clone();
            g1.SetAllGreen(5);
            SimConfig g2 = a.Clone();
            g2.SetAllGreen(40);
            Simulation sg1 = new Simulation(g1);
            Simulation sg2 = new Simulation(g2);
            sg1.RunSteps(200);
            sg2.RunSteps(200);
            Check("Гэрлийн хугацаа өөр байсан ч машин ирэлт (Arrived) ижил", Same(sg1.Arrived, sg2.Arrived));

            int[] counts = x.WaitHistogram.ValuesInOrder();
            int sum = 0;
            for (int i = 0; i < counts.Length; i++) sum += counts[i];
            Check("BST histogram-ын нийлбэр = нэвтэрсэн машины тоо", sum == x.TotalPassed());

            int logTotal = 0;
            for (int d = 0; d < 4; d++) logTotal += x.PassedLog[d].Count;
            Check("Linked list бүртгэлийн нийт урт = нэвтэрсэн машины тоо", logTotal == x.TotalPassed());

            BinarySearchTree<OptResult> tree = Optimizer.Run(a, 300, 5, 30, 5, new int[] { 3 });
            OptResult[] ranked = tree.ValuesInOrder();
            bool sorted = ranked.Length == 6;
            for (int i = 1; i < ranked.Length; i++) if (ranked[i - 1].AvgWait > ranked[i].AvgWait + 0.001) sorted = false;
            long mk;
            OptResult best;
            bool hasMin = tree.TryMin(out mk, out best);
            Check("Оновчлол: 6 тохиргоо BST-д дундаж хүлээлтээр эрэмбэлэгдэж, Min = хамгийн сайн",
                sorted && hasMin && best == ranked[0]);

            Check("[хязгаар] Оновчлолын буруу муж -> exception",
                Throws(delegate () { Optimizer.Run(a, 10, 5, 1, 1, new int[] { 3 }); }));
        }
    }
}