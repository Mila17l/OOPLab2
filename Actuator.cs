using System;
using System.Windows.Forms;

namespace OOPLab2.Models
{
    public class Actuator : Device
    {
        public int ActuatorId { get; set; }
        public string ImpactType { get; set; }
        public decimal Power { get; set; } // 0-100%
        public string Mode { get; set; } // "day" или "night"

        private Timer _timer;

        public void TurnOnAfterMinutes(int minutes)
        {
            if (!IsActive)
            {
                _timer = new Timer();
                _timer.Interval = minutes * 60000;
                _timer.Tick += (s, e) =>
                {
                    Activate();
                    _timer.Stop();
                };
                _timer.Start();
            }
        }

        public void TurnOffAfterMinutes(int minutes)
        {
            if (IsActive)
            {
                _timer = new Timer();
                _timer.Interval = minutes * 60000;
                _timer.Tick += (s, e) =>
                {
                    Deactivate();
                    _timer.Stop();
                };
                _timer.Start();
            }
        }

        public void DayMode()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException("Устройство не активно");
            }
            Mode = "day";
            Power = 100;
        }

        public void NightMode()
        {
            if (!IsActive)
            {
                throw new InvalidOperationException("Устройство не активно");
            }
            Mode = "night";
            Power = 20;
        }

        public override string GetStatus()
        {
            string baseStatus = base.GetStatus();
            string modeText = Mode == "day" ? "Дневной" : "Ночной";
            return $"{baseStatus}\nТип воздействия: {ImpactType}, Мощность: {Power}%\nРежим: {modeText}";
        }

        public override void Reset()
        {
            base.Reset();
            Power = 0;
            Mode = "day";
            ImpactType = "Не задан";
        }
    }
}