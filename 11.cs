using System;
using System.Globalization;
using System.Text;
using System.Threading;
using TrafficSim.DataStructures;
using TrafficSim.Engine;
using TrafficSim.Models;
using TrafficSim.Tests;

namespace TrafficSim
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            if (args.Length > 0 && args[0] == "test")
                return TestRunner.RunAll() == 0 ? 0 : 1;

            if (args.Length > 0 && args[0] == "demo")
                return Demo(args);

            Interactive();
            return 0;
        }

        // dotnet run -- demo 42 100 0.3
        private static int Demo(string[] args)
        {
            SimConfig cfg = new SimConfig();
            int steps = 100;
            double p = 0.3;
            int seed;
            if (args.Length > 1 && int.TryParse(args[1], out seed)) cfg.Seed = seed;
            int parsedSteps;
            if (args.Length > 2 && int.TryParse(args[2], out parsedSteps) && parsedSteps > 0) steps = parsedSteps;
            if (args.Length > 3) p = ParseDouble(args[3], 0.3);
            cfg.SetAllProbability(p);

            Simulation sim = new Simulation(cfg);
            sim.RunSteps(steps);
            Console.WriteLine("seed=" + cfg.Seed + ", алхам=" + steps + ", магадлал=" + p.ToString(CultureInfo.InvariantCulture));
            for (int d = 0; d < 4; d++)
                Console.WriteLine(DirectionNames.Full[d].PadRight(8) + " ирсэн=" + sim.Arrived[d]
                    + " нэвтэрсэн=" + sim.Passed[d] + " хүлээж буй=" + sim.Queues[d].Count);
            Console.WriteLine("НИЙТ нэвтэрсэн=" + sim.TotalPassed() + " хүлээж буй=" + sim.TotalWaiting());
            Console.WriteLine();
            Console.WriteLine(StatsReport.Build(sim));
            return 0;
        }

        private static void Interactive()
        {
            SimConfig cfg = new SimConfig();
            Simulation sim = new Simulation(cfg);
            int delayMs = 200;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Замын хөдөлгөөн ба гэрлэн дохионы симуляц (DSA221) ===");
                Console.WriteLine("Алхам: " + sim.Time + " | seed: " + cfg.Seed);
                Console.WriteLine("1. Эхлүүлэх / үргэлжлүүлэх (дурын товчоор зогсооно)");
                Console.WriteLine("2. 1 алхам");
                Console.WriteLine("3. N алхмыг шууд (хурдан) ажиллуулах");
                Console.WriteLine("4. Дахин эхлүүлэх (ижил seed-ээр эхнээс)");
                Console.WriteLine("5. Машин гараар нэмэх");
                Console.WriteLine("6. Тохиргоо (seed, магадлал, гэрлийн хугацаа ...)");
                Console.WriteLine("7. Статистик тайлан");
                Console.WriteLine("8. Хугацааны оновчлол (нэмэлт №5)");
                Console.WriteLine("9. Тест ажиллуулах");
                Console.WriteLine("0. Гарах");
                Console.Write("Сонголт: ");
                string choice = Console.ReadLine();
                if (choice == null) return;
                choice = choice.Trim();

                if (choice == "0") return;
                else if (choice == "1")
                {
                    int maxSteps = ReadInt("Хэдэн алхам хүртэл ажиллуулах вэ", 300, 1, 1000000);
                    delayMs = ReadInt("Алхам бүрийн саатал (мс)", delayMs, 0, 5000);
                    RunContinuous(sim, maxSteps, delayMs);
                }
                else if (choice == "2") { sim.DoStep(); DrawLine(sim); }
                else if (choice == "3")
                {
                    int n = ReadInt("Хэдэн алхам", 100, 1, 1000000);
                    sim.RunSteps(n);
                    DrawLine(sim);
                    PrintSummary(sim);
                }
                else if (choice == "4") { sim.Reset(); Console.WriteLine("Дахин эхэллээ (алхам 0)."); }
                else if (choice == "5")
                {
                    int dir = ReadInt("Чиглэл (1=Хойд 2=Зүүн 3=Өмнөд 4=Баруун)", 1, 1, 4) - 1;
                    int cnt = ReadInt("Хэдэн машин", 1, 1, 1000);
                    int added = 0;
                    for (int i = 0; i < cnt; i++) if (sim.AddCarManually(dir)) added++;
                    Console.WriteLine(added + " машин нэмэгдлээ" + (added < cnt ? " (дараалал дүүрсэн)" : "") + ".");
                }
                else if (choice == "6") Settings(cfg, sim);
                else if (choice == "7") Console.WriteLine(StatsReport.Build(sim));
                else if (choice == "8") Optimize(cfg);
                else if (choice == "9") TestRunner.RunAll();
                else Console.WriteLine("Буруу сонголт.");
            }
        }

        private static void RunContinuous(Simulation sim, int maxSteps, int delayMs)
        {
            Console.WriteLine("(Дурын товч дарж зогсооно)");
            while (sim.Time < maxSteps)
            {
                sim.DoStep();
                DrawLine(sim);
                Thread.Sleep(delayMs);
                try
                {
                    if (Console.KeyAvailable) { Console.ReadKey(true); Console.WriteLine("-- Зогсоолоо --"); break; }
                }
                catch (InvalidOperationException) { }
            }
            PrintSummary(sim);
        }

        private static string StateText(Simulation sim, int d)
        {
            LightState s = sim.Light.GetState(d);
            if (s == LightState.Green) return "G:" + sim.Light.Remaining.ToString().PadLeft(2);
            if (s == LightState.Yellow) return "Y:" + sim.Light.Remaining.ToString().PadLeft(2);
            return "R   ";
        }

        private static void DrawLine(Simulation sim)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("t=").Append(sim.Time.ToString().PadLeft(4)).Append(" |");
            for (int d = 0; d < 4; d++)
            {
                sb.Append(' ').Append(DirectionNames.Full[d].Substring(0, 2)).Append(' ')
                  .Append('[').Append(StateText(sim, d)).Append("] ")
                  .Append("дар=").Append(sim.Queues[d].Count.ToString().PadLeft(3))
                  .Append(" нэв=").Append(sim.Passed[d].ToString().PadLeft(3)).Append(" |");
            }
            Console.WriteLine(sb.ToString());
        }

        private static void PrintSummary(Simulation sim)
        {
            Console.WriteLine("Нэвтэрсэн (чиглэл бүр): " + Join(sim.Passed) + " | Хүлээж буй: "
                + sim.Queues[0].Count + ", " + sim.Queues[1].Count + ", " + sim.Queues[2].Count + ", " + sim.Queues[3].Count
                + " | Нийт нэвтэрсэн " + sim.TotalPassed() + ", хүлээж буй " + sim.TotalWaiting());
        }

        private static string Join(int[] a)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < a.Length; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(DirectionNames.Full[i]).Append('=').Append(a[i]);
            }
            return sb.ToString();
        }

        private static void Settings(SimConfig cfg, Simulation sim)
        {
            Console.WriteLine("Одоогийн тохиргоо: seed=" + cfg.Seed + ", шар=" + cfg.YellowTime
                + ", нэвтрэх чадал=" + cfg.PassPerStep + " машин/алхам, дарааллын хэмжээ=" + cfg.QueueCapacity);
            for (int d = 0; d < 4; d++)
                Console.WriteLine("  " + DirectionNames.Full[d] + ": магадлал=" + cfg.Probability[d].ToString(CultureInfo.InvariantCulture)
                    + ", ногоон=" + cfg.GreenTime[d]);
            Console.WriteLine("1. seed  2. бүх чиглэлийн магадлал  3. нэг чиглэлийн магадлал");
            Console.WriteLine("4. бүх ногоон хугацаа  5. нэг чиглэлийн ногоон  6. шар хугацаа");
            Console.WriteLine("7. нэвтрэх чадал  8. дарааллын хэмжээ  0. буцах");
            Console.Write("Сонголт: ");
            string c = Console.ReadLine();
            if (c == null) return;
            c = c.Trim();

            bool needReset = false;
            if (c == "1") { cfg.Seed = ReadInt("Seed", cfg.Seed, int.MinValue, int.MaxValue); needReset = true; }
            else if (c == "2") { cfg.SetAllProbability(ReadDouble("Магадлал (0..1)", 0.3, 0.0, 1.0)); needReset = true; }
            else if (c == "3")
            {
                int d = ReadInt("Чиглэл (1=Хойд 2=Зүүн 3=Өмнөд 4=Баруун)", 1, 1, 4) - 1;
                cfg.Probability[d] = ReadDouble("Магадлал (0..1)", cfg.Probability[d], 0.0, 1.0);
                needReset = true;
            }
            else if (c == "4") cfg.SetAllGreen(ReadInt("Ногоон (сек)", 20, 1, 600));
            else if (c == "5")
            {
                int d = ReadInt("Чиглэл (1=Хойд 2=Зүүн 3=Өмнөд 4=Баруун)", 1, 1, 4) - 1;
                cfg.GreenTime[d] = ReadInt("Ногоон (сек)", cfg.GreenTime[d], 1, 600);
            }
            else if (c == "6") cfg.YellowTime = ReadInt("Шар (сек)", 3, 1, 60);
            else if (c == "7") { cfg.PassPerStep = ReadInt("Нэвтрэх чадал (машин/алхам)", 2, 1, 10); needReset = true; }
            else if (c == "8") { cfg.QueueCapacity = ReadInt("Дарааллын хэмжээ", 200, 1, 100000); needReset = true; }

            if (needReset)
            {
                sim.Reset();
                Console.WriteLine("Тохиргоо өөрчлөгдсөн тул симуляц дахин эхэллээ.");
            }
            else if (c != "0")
            {
                Console.WriteLine("Гэрлийн хугацаа дараагийн төлвөөс хойш үйлчилнэ.");
            }
        }

        private static void Optimize(SimConfig cfg)
        {
            int steps = ReadInt("Тохиргоо бүрийг хэдэн алхам ажиллуулах", 1000, 10, 1000000);
            int gMin = ReadInt("Ногоон доод (сек)", 5, 1, 600);
            int gMax = ReadInt("Ногоон дээд (сек)", 60, gMin, 600);
            int gStep = ReadInt("Ногоон алхам (сек)", 5, 1, 600);

            BinarySearchTree<OptResult> tree = Optimizer.Run(cfg, steps, gMin, gMax, gStep, new int[] { 3, 5 });
            OptResult[] ranked = tree.ValuesInOrder();

            Console.WriteLine("Ижил seed=" + cfg.Seed + ", " + steps + " алхам. Дундаж хүлээлтээр эрэмбэлсэн (сайнаас муу руу):");
            Console.WriteLine("Эрэмбэ | Ногоон | Шар | Дундаж хүлээлт | Нэвтэрсэн | Хүлээж буй | Буцсан");
            int show = ranked.Length < 10 ? ranked.Length : 10;
            for (int i = 0; i < show; i++)
            {
                OptResult r = ranked[i];
                Console.WriteLine((i + 1).ToString().PadLeft(6) + " | " + r.Green.ToString().PadLeft(6) + " | "
                    + r.Yellow.ToString().PadLeft(3) + " | " + r.AvgWait.ToString("F2").PadLeft(14) + " | "
                    + r.Passed.ToString().PadLeft(9) + " | " + r.Waiting.ToString().PadLeft(10) + " | "
                    + r.Rejected.ToString().PadLeft(6));
            }
            OptResult worst = ranked[ranked.Length - 1];
            Console.WriteLine("Хамгийн сайн: ногоон " + ranked[0].Green + " сек, шар " + ranked[0].Yellow
                + " сек (дундаж " + ranked[0].AvgWait.ToString("F2") + " сек). Хамгийн муу: ногоон " + worst.Green
                + " сек (дундаж " + worst.AvgWait.ToString("F2") + " сек).");
        }

        private static double ParseDouble(string s, double def)
        {
            double v;
            if (double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) return v;
            return def;
        }

        private static int ReadInt(string prompt, int def, int min, int max)
        {
            Console.Write(prompt + " [" + def + "]: ");
            string s = Console.ReadLine();
            int v;
            if (s != null && int.TryParse(s.Trim(), out v) && v >= min && v <= max) return v;
            Console.WriteLine("(Үгүй/буруу утга тул " + def + " авлаа)");
            return def;
        }

        private static double ReadDouble(string prompt, double def, double min, double max)
        {
            Console.Write(prompt + " [" + def.ToString(CultureInfo.InvariantCulture) + "]: ");
            string s = Console.ReadLine();
            if (s != null)
            {
                double v;
                if (double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                    && v >= min && v <= max) return v;
            }
            Console.WriteLine("(Буруу утга тул " + def.ToString(CultureInfo.InvariantCulture) + " авлаа)");
            return def;
        }
    }
}