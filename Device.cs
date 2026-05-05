using System;

namespace OOPLab2.Models
{
    public abstract class Device
    {
        public int DeviceId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public decimal PowerConsumption { get; set; }

        public virtual void Activate()
        {
            IsActive = true;
        }

        public virtual void Deactivate()
        {
            IsActive = false;
        }

        public virtual string GetStatus()
        {
            return $"Устройство: {Name}, Активно: {IsActive}, Потребление: {PowerConsumption} Вт";
        }

        public virtual void Reset()
        {
            IsActive = false;
            PowerConsumption = 0;
        }
    }
}