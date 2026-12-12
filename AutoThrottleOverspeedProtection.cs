namespace AutoFly;

public readonly record struct AutoThrottleOverspeedProtection(bool AtOrAboveLimit, double ReductionPercentPerSecond)
{
    private const double StartFraction = 0.90;
    private const double MaximumReductionPercentPerSecond = 10.0;
    private const double LimitThrottlePercent = 20.0;

    public bool IsActive => AtOrAboveLimit || ReductionPercentPerSecond > 0.0;

    public static double StartSpeedKnots(double maxKnots) => maxKnots * StartFraction;

    public static AutoThrottleOverspeedProtection Evaluate(double indicatedAirspeedKnots, double maxKnots)
    {
        if (!double.IsFinite(indicatedAirspeedKnots) || !double.IsFinite(maxKnots) || maxKnots <= 0.0)
            return default;

        if (indicatedAirspeedKnots >= maxKnots)
            return new(true, 0.0);

        double startKnots = StartSpeedKnots(maxKnots);
        double fraction = Math.Clamp((indicatedAirspeedKnots - startKnots) / (maxKnots - startKnots), 0.0, 1.0);
        return new(false, fraction * MaximumReductionPercentPerSecond);
    }

    public double Apply(double measuredThrottlePercent, double elapsedSeconds) => AtOrAboveLimit
        ? Math.Min(measuredThrottlePercent, LimitThrottlePercent)
        : Math.Max(0.0, measuredThrottlePercent - ReductionPercentPerSecond * Math.Clamp(elapsedSeconds, 0.0, 1.0));
}