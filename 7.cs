using System;

namespace TrafficSim.Models
{
    public enum LightState { Red, Yellow, Green }

    public class TrafficLight
    {
        private readonly SimConfig cfg;
        private int current;
        private LightState phase;
        private int remaining;

        public TrafficLight(SimConfig config)
        {
            cfg = config;
            current = 0;
            phase = LightState.Green;
            // Tick() алхам бүрийн эхэнд дуудагддаг тул анхны ногоон GreenTime алхам үргэлжлэхийн тулд +1
            remaining = Math.Max(1, cfg.GreenTime[0]) + 1;
        }

        public int GreenDirection { get { return current; } }
        public LightState Phase { get { return phase; } }
        public int Remaining { get { return remaining; } }

        public LightState GetState(int direction)
        {
            if (direction != current) return LightState.Red;
            return phase;
        }

        public bool CanPass(int direction)
        {
            return direction == current && phase == LightState.Green;
        }

        public void Tick()
        {
            remaining--;
            if (remaining > 0) return;

            if (phase == LightState.Green)
            {
                phase = LightState.Yellow;
                remaining = Math.Max(1, cfg.YellowTime);
            }
            else
            {
                current = (current + 1) % 4;
                phase = LightState.Green;
                remaining = Math.Max(1, cfg.GreenTime[current]);
            }
        }
    }
}