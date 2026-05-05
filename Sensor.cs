using System;

namespace OOPLab2.Models
{
    public class Sensor : Device
    {
        public int SensorId { get; set; }
        public string SensorType { get; set; }
        public int PollingFrequency { get; set; }
        public decimal MinThreshold { get; set; }
        public decimal MaxThreshold { get; set; }

        private Random _random = new Random();

        public double GetData()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException("Сенсор не активен");
            }

            double min = (double)MinThreshold;
            double max = (double)MaxThreshold;
            return min + _random.NextDouble() * (max - min);
        }

        public void SetThresholds(double min, double max)
        {
            MinThreshold = (decimal)min;
            MaxThreshold = (decimal)max;

            if (MinThreshold > MaxThreshold)
            {
                var temp = MinThreshold;
                MinThreshold = MaxThreshold;
                MaxThreshold = temp;
            }
        }

        public override string GetStatus()
        {
            string baseStatus = base.GetStatus();
            return $"{baseStatus}\nТип: {SensorType}, Частота: {PollingFrequency} сек\nДиапазон: [{MinThreshold} - {MaxThreshold}]";
        }

        public override void Reset()
        {
            base.Reset();
            PollingFrequency = 1;
            MinThreshold = 0;
            MaxThreshold = 100;
            SensorType = "Не задан";
        }
    }
}