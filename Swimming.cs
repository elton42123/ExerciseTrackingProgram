using System;

public class Swimming : Activity
{
    private int _laps;
    private const double _metersPerLap = 50;
    private const double _metersToMiles = 0.00062;

    public Swimming(DateTime date, int lengthInMinutes, int laps) 
        : base(date, lengthInMinutes)
    {
        _laps = laps;
    }

    public override double GetDistance() => _laps * _metersPerLap * _metersToMiles;

    public override double GetSpeed() => (GetDistance() / LengthInMinutes) * 60;

    public override double GetPace() => LengthInMinutes / GetDistance();
}
