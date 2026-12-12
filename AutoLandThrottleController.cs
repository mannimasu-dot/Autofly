namespace AutoFly;

public readonly record struct AutoLandThrottleState(double FilteredIas, double RampedTarget, double CommandPercent);

public readonly record struct AutoLandThrottleInput(double Ias, double TargetIas, double MeasuredPercent,
    double ElapsedSeconds, double MinimumPercent, double MaximumPercent, bool ReduceToMinimum = false,
    double ProportionalScale = 1.0, double IntegralScale = 1.0);

/// <summary>Stetige AutoLand-Schubführung mit begrenzter Stellrate und stoßfreier Übernahme.</summary>
public static class AutoLandThrottleController
{
    private const double ProportionalGain = 1.8;
    private const double IntegralGain = 0.10;
    private const double IasFilterSeconds = 1.5;
    private const double TargetSlewKnotsPerSecond = 1.4;
    private const double IncreasePercentPerSecond = 3.0;
    private const double DecreasePercentPerSecond = 5.0;

    public static AutoLandThrottleState Update(AutoLandThrottleState? previous, AutoLandThrottleInput input)
    {
        double dt = input.ElapsedSeconds;
        if (previous is not { } state || dt <= 0 || dt > 2)
            return new(input.Ias, input.Ias, Math.Clamp(input.MeasuredPercent, input.MinimumPercent, input.MaximumPercent));

        double filtered = state.FilteredIas + (1 - Math.Exp(-dt / IasFilterSeconds)) * (input.Ias - state.FilteredIas);
        double target = state.RampedTarget + Math.Clamp(input.TargetIas - state.RampedTarget,
            -TargetSlewKnotsPerSecond * dt, TargetSlewKnotsPerSecond * dt);
        double error = target - filtered;
        double previousError = state.RampedTarget - state.FilteredIas;
        double delta = input.ReduceToMinimum ? input.MinimumPercent - state.CommandPercent
            : ProportionalGain * input.ProportionalScale * (error - previousError) + IntegralGain * input.IntegralScale * error * dt;
        // Nur die tatsächlich freigegebene Stellbewegung speichern (kein Auflaufen an den Grenzen).
        double command = Math.Clamp(state.CommandPercent + Math.Clamp(delta,
            -DecreasePercentPerSecond * dt, IncreasePercentPerSecond * dt), input.MinimumPercent, input.MaximumPercent);
        return new(filtered, target, command);
    }
}