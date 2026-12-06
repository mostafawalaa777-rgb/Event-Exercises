using System;

namespace Events
{
    internal class Thermostat
    {
        public event EventHandler<TemperatureChangedArgs> TemperatureChange;
        private double OldTemperature;
        private double CurrentTemperature;

        public void SetTemperatureChange(double NewTemperature)
        {
            if (NewTemperature != CurrentTemperature)
            {
                OldTemperature = CurrentTemperature;
                CurrentTemperature = NewTemperature;

                OnTemperatureChange(OldTemperature, CurrentTemperature);
            }
        }
        protected virtual void OnTemperatureChange(double OldTemperature, double CurrentTemperature)
        {
            OnTemperatureChange(new TemperatureChangedArgs(OldTemperature, CurrentTemperature));
        }
        private void OnTemperatureChange(TemperatureChangedArgs e)
        { 
            TemperatureChange?.Invoke(this, e);
        }
    }
}
