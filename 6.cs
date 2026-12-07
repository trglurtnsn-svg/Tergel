namespace TrafficSim.Models
{
    public class SimConfig
    {
        public int Seed = 42;
        public double[] Probability = new double[] { 0.3, 0.3, 0.3, 0.3 };
        public int[] GreenTime = new int[] { 20, 20, 20, 20 };
        public int YellowTime = 3;
        public int PassPerStep = 2;
        public int QueueCapacity = 200;

        public SimConfig Clone()
        {
            SimConfig c = new SimConfig();
            c.Seed = Seed;
            c.YellowTime = YellowTime;
            c.PassPerStep = PassPerStep;
            c.QueueCapacity = QueueCapacity;
            for (int d = 0; d < 4; d++)
            {
                c.Probability[d] = Probability[d];
                c.GreenTime[d] = GreenTime[d];
            }
            return c;
        }

        public void SetAllGreen(int seconds)
        {
            for (int d = 0; d < 4; d++) GreenTime[d] = seconds;
        }

        public void SetAllProbability(double p)
        {
            for (int d = 0; d < 4; d++) Probability[d] = p;
        }
    }
}