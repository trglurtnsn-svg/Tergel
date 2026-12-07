namespace TrafficSim.Models
{
    public static class DirectionNames
    {
        public static readonly string[] Full = { "Хойд", "Зүүн", "Өмнөд", "Баруун" };
    }

    public class Car
    {
        public int Id;
        public int Direction;
        public int ArrivalStep;
        public int PassStep = -1;

        public Car(int id, int direction, int arrivalStep)
        {
            Id = id;
            Direction = direction;
            ArrivalStep = arrivalStep;
        }

        public int WaitTime { get { return PassStep - ArrivalStep; } }
    }
}