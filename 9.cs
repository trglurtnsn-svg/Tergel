using System;
using System.Text;
using TrafficSim.DataStructures;
using TrafficSim.Models;

namespace TrafficSim.Engine
{
    public static class StatsReport
    {
        public static string Build(Simulation sim)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("================ ТАЙЛАН (алхам " + sim.Time + ", seed " + sim.Config.Seed + ") ================");
            sb.AppendLine("Чиглэл    | Ирсэн | Нэвтэрсэн | Хүлээж буй | Дүүрсэнд буцсан | Дундаж хүлээлт | Хамгийн их | Max дараалал");

            int busiest = 0;
            int longestAvg = 0;
            double longestAvgValue = -1;

            for (int d = 0; d < 4; d++)
            {
                long sum = 0;
                int max = 0;
                int n = 0;
                for (SinglyLinkedList<Car>.Node cur = sim.PassedLog[d].Head; cur != null; cur = cur.Next)
                {
                    int w = cur.Value.WaitTime;
                    sum += w;
                    if (w > max) max = w;
                    n++;
                }
                double avg = n == 0 ? 0.0 : (double)sum / n;
                if (avg > longestAvgValue) { longestAvgValue = avg; longestAvg = d; }
                if (sim.Arrived[d] > sim.Arrived[busiest]) busiest = d;

                sb.AppendLine(DirectionNames.Full[d].PadRight(9) + " | "
                    + sim.Arrived[d].ToString().PadLeft(5) + " | "
                    + n.ToString().PadLeft(9) + " | "
                    + sim.Queues[d].Count.ToString().PadLeft(10) + " | "
                    + sim.Rejected[d].ToString().PadLeft(15) + " | "
                    + avg.ToString("F2").PadLeft(14) + " | "
                    + max.ToString().PadLeft(10) + " | "
                    + sim.MaxQueue[d].ToString().PadLeft(6));
            }

            int totalArrived = 0;
            for (int d = 0; d < 4; d++) totalArrived += sim.Arrived[d];
            sb.AppendLine("Нийт: ирсэн " + totalArrived + ", нэвтэрсэн " + sim.TotalPassed()
                + ", хүлээж буй " + sim.TotalWaiting() + ", дүүрсэнд буцсан " + sim.TotalRejected());
            sb.AppendLine("Бүх машины дундаж хүлээлт (хүлээж буйг оруулан): " + sim.AverageWaitAll().ToString("F2") + " сек");
            sb.AppendLine("Хамгийн ачаалалтай чиглэл (ирсэн машин): " + DirectionNames.Full[busiest]);
            sb.AppendLine("Хамгийн удаан хүлээлгэсэн чиглэл (дундаж): " + DirectionNames.Full[longestAvg]);

            long[] waits = sim.WaitHistogram.KeysInOrder();
            int[] counts = sim.WaitHistogram.ValuesInOrder();
            int total = 0;
            for (int i = 0; i < counts.Length; i++) total += counts[i];

            if (total == 0)
            {
                sb.AppendLine("Нэвтэрсэн машин байхгүй тул хүлээлтийн тархалт гарахгүй.");
                return sb.ToString();
            }

            int medianTarget = (total + 1) / 2;
            int p90Target = (int)Math.Ceiling(0.9 * total);
            long median = -1;
            long p90 = -1;
            int cum = 0;
            for (int i = 0; i < waits.Length; i++)
            {
                cum += counts[i];
                if (median < 0 && cum >= medianTarget) median = waits[i];
                if (p90 < 0 && cum >= p90Target) p90 = waits[i];
            }
            sb.AppendLine("Хүлээлт (BST): min " + waits[0] + " сек, median " + median + " сек, 90-р перцентиль " + p90
                + " сек, max " + waits[waits.Length - 1] + " сек");

            int bucketSize = 5;
            int maxWait = (int)waits[waits.Length - 1];
            int[] buckets = new int[maxWait / bucketSize + 1];
            for (int i = 0; i < waits.Length; i++) buckets[(int)waits[i] / bucketSize] += counts[i];
            sb.AppendLine("Хүлээлтийн тархалт:");
            for (int b = 0; b < buckets.Length; b++)
            {
                int lo = b * bucketSize;
                int hi = lo + bucketSize - 1;
                int bars = buckets[b] * 40 / total;
                sb.AppendLine("  " + (lo + "-" + hi).PadRight(8) + " сек | " + new string('#', bars) + " " + buckets[b]);
            }

            SinglyLinkedList<Car> all = new SinglyLinkedList<Car>();
            for (int d = 0; d < 4; d++)
                for (SinglyLinkedList<Car>.Node cur = sim.PassedLog[d].Head; cur != null; cur = cur.Next)
                    all.AddLast(cur.Value);
            all.Sort(delegate (Car a, Car b) { return b.WaitTime.CompareTo(a.WaitTime); });
            sb.AppendLine("Хамгийн удаан хүлээсэн машинууд:");
            int shown = 0;
            for (SinglyLinkedList<Car>.Node cur = all.Head; cur != null && shown < 5; cur = cur.Next, shown++)
                sb.AppendLine("  #" + cur.Value.Id + " (" + DirectionNames.Full[cur.Value.Direction] + ") ирсэн t="
                    + cur.Value.ArrivalStep + ", нэвтэрсэн t=" + cur.Value.PassStep + ", хүлээлт " + cur.Value.WaitTime + " сек");
            return sb.ToString();
        }
    }
}