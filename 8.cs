using System;
using TrafficSim.DataStructures;
using TrafficSim.Models;

namespace TrafficSim.Engine
{
    public class Simulation
    {
        private readonly SimConfig cfg;
        private Random rnd;
        private TrafficLight light;
        private CircularQueue<Car>[] queues;           // circular array queue
        private SinglyLinkedList<Car>[] passedLog;     // linked list
        private BinarySearchTree<int> waitHistogram;   // BST: хүлээлт -> машины тоо
        private int time;
        private int nextId;

        public int[] Arrived;
        public int[] Rejected;
        public int[] Passed;
        public long[] TotalWaitPassed;
        public int[] MaxQueue;
        public long[] QueueSteps;

        public Simulation(SimConfig config)
        {
            cfg = config;
            Reset();
        }

        public SimConfig Config { get { return cfg; } }
        public int Time { get { return time; } }
        public TrafficLight Light { get { return light; } }
        public CircularQueue<Car>[] Queues { get { return queues; } }
        public SinglyLinkedList<Car>[] PassedLog { get { return passedLog; } }
        public BinarySearchTree<int> WaitHistogram { get { return waitHistogram; } }

        public void Reset()
        {
            rnd = new Random(cfg.Seed);
            light = new TrafficLight(cfg);
            queues = new CircularQueue<Car>[4];
            passedLog = new SinglyLinkedList<Car>[4];
            for (int d = 0; d < 4; d++)
            {
                queues[d] = new CircularQueue<Car>(cfg.QueueCapacity);
                passedLog[d] = new SinglyLinkedList<Car>();
            }
            waitHistogram = new BinarySearchTree<int>();
            Arrived = new int[4];
            Rejected = new int[4];
            Passed = new int[4];
            TotalWaitPassed = new long[4];
            MaxQueue = new int[4];
            QueueSteps = new long[4];
            time = 0;
            nextId = 1;
        }

        /// Нэг алхам (1 секунд)
        public void DoStep()
        {
            time++;

            // 1) Машин ирэх
            for (int d = 0; d < 4; d++)
                if (rnd.NextDouble() < cfg.Probability[d])
                    SpawnCar(d);

            // 2) Гэрлийн хугацаа
            light.Tick();

            // 3) Ногоон чиглэлээс нэвтрүүлэх
            PassCars();

            // 4) Статистик
            UpdateStats();
        }

        public void RunSteps(int n)
        {
            for (int i = 0; i < n; i++) DoStep();
        }

        public bool AddCarManually(int direction)
        {
            return SpawnCar(direction);
        }

        private bool SpawnCar(int d)
        {
            Arrived[d]++;
            Car car = new Car(nextId, d, time);
            if (queues[d].Enqueue(car))
            {
                nextId++;
                return true;
            }
            Rejected[d]++;
            return false;
        }

        private void PassCars()
        {
            for (int d = 0; d < 4; d++)
            {
                if (!light.CanPass(d)) continue;
                int budget = cfg.PassPerStep;
                while (budget > 0 && !queues[d].IsEmpty)
                {
                    Car car = queues[d].Dequeue();
                    car.PassStep = time;
                    int wait = car.WaitTime;
                    Passed[d]++;
                    TotalWaitPassed[d] += wait;
                    passedLog[d].AddLast(car);

                    int count;
                    if (waitHistogram.TryFind(wait, out count)) waitHistogram.Insert(wait, count + 1);
                    else waitHistogram.Insert(wait, 1);
                    budget--;
                }
            }
        }

        private void UpdateStats()
        {
            for (int d = 0; d < 4; d++)
            {
                int len = queues[d].Count;
                QueueSteps[d] += len;
                if (len > MaxQueue[d]) MaxQueue[d] = len;
            }
        }

        public int TotalPassed()
        {
            int s = 0;
            for (int d = 0; d < 4; d++) s += Passed[d];
            return s;
        }

        public int TotalWaiting()
        {
            int s = 0;
            for (int d = 0; d < 4; d++) s += queues[d].Count;
            return s;
        }

        public int TotalRejected()
        {
            int s = 0;
            for (int d = 0; d < 4; d++) s += Rejected[d];
            return s;
        }

        public double AverageWaitAll()
        {
            long sum = 0;
            long cnt = 0;
            for (int d = 0; d < 4; d++)
            {
                sum += TotalWaitPassed[d];
                cnt += Passed[d];
                for (int i = 0; i < queues[d].Count; i++)
                {
                    sum += time - queues[d].ElementAt(i).ArrivalStep;
                    cnt++;
                }
            }
            return cnt == 0 ? 0.0 : (double)sum / cnt;
        }
    }
}