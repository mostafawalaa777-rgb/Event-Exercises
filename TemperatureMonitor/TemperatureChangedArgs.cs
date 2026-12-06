using System;

namespace Events
{
    internal class TemperatureChangedArgs: EventArgs
    {
        public double OldTemperature { get; }
        public double NewTemperature { get; }
        public double Diffrance { get; }

        public TemperatureChangedArgs(double OldTemperature, double NewTemperature)
        {
            this.OldTemperature = OldTemperature;
            this.NewTemperature = NewTemperature;
            this.Diffrance = NewTemperature - OldTemperature;
        }
    }
}
