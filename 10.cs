using System;
using TrafficSim.DataStructures;
using TrafficSim.Models;

namespace TrafficSim.Engine
{
    public class OptResult
    {
        public int Id;
        public int Green;
        public int Yellow;
        public double AvgWait;
        public int Passed;
        public int Waiting;
        public int Rejected;
    }

    public static class Optimizer
    {
        public static BinarySearchTree<OptResult> Run(SimConfig baseConfig, int steps,
            int greenMin, int greenMax, int greenStep, int[] yellows)
        {
            if (greenStep <= 0 || greenMin <= 0 || greenMax < greenMin)
                throw new ArgumentException("bad green range");

            BinarySearchTree<OptResult> tree = new BinarySearchTree<OptResult>();
            int id = 0;
            for (int yi = 0; yi < yellows.Length; yi++)
            {
                for (int g = greenMin; g <= greenMax; g += greenStep)
                {
                    id++;
                    SimConfig c = baseConfig.Clone();
                    c.SetAllGreen(g);
                    c.YellowTime = yellows[yi];
                    Simulation sim = new Simulation(c);
                    sim.RunSteps(steps);

                    OptResult r = new OptResult();
                    r.Id = id;
                    r.Green = g;
                    r.Yellow = yellows[yi];
                    r.AvgWait = sim.AverageWaitAll();
                    r.Passed = sim.TotalPassed();
                    r.Waiting = sim.TotalWaiting();
                    r.Rejected = sim.TotalRejected();

                    long key = (long)Math.Round(r.AvgWait * 1000.0) * 10000L + id;
                    tree.Insert(key, r);
                }
            }
            return tree;
        }
    }
}