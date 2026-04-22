using System;

namespace RoofBlockCalculator;

/// <summary>
/// Computes the volume of an "Offset Dome Block" — a unique irregular solid that consists of:
///   1. A rectangular base block of length L, width W and height H.
///   2. A half-ellipsoid dome resting on top of the block, with semi-axes a, b, c.
///      The dome is "offset" because its footprint (a, b) does not have to match the
///      base block's footprint (L, W) and it can be positioned off-centre, but its
///      volume is still (2/3) * pi * a * b * c.
///   3. A cylindrical bore of radius r drilled vertically through the entire block
///      (height H). The bore removes material from the rectangular base.
///
/// Total volume:
///     V = (L * W * H) + (2/3) * pi * a * b * c - (pi * r^2 * H)
///
/// All inputs are validated. Distances are unitless (the UI labels them as metres).
/// </summary>
public static class VolumeCalculator
{
    public sealed record DomeBlockInput(
        double Length,
        double Width,
        double Height,
        double DomeSemiAxisA,
        double DomeSemiAxisB,
        double DomeSemiAxisC,
        double BoreRadius);

    public sealed record DomeBlockResult(
        double BlockVolume,
        double DomeVolume,
        double BoreVolume,
        double TotalVolume);

    public static DomeBlockResult Calculate(DomeBlockInput input)
    {
        ValidatePositive(input.Length, nameof(input.Length));
        ValidatePositive(input.Width, nameof(input.Width));
        ValidatePositive(input.Height, nameof(input.Height));
        ValidatePositive(input.DomeSemiAxisA, nameof(input.DomeSemiAxisA));
        ValidatePositive(input.DomeSemiAxisB, nameof(input.DomeSemiAxisB));
        ValidatePositive(input.DomeSemiAxisC, nameof(input.DomeSemiAxisC));

        if (input.BoreRadius < 0)
        {
            throw new ArgumentException("Bore radius cannot be negative.", nameof(input.BoreRadius));
        }

        double maxBoreRadius = Math.Min(input.Length, input.Width) / 2.0;
        if (input.BoreRadius > maxBoreRadius)
        {
            throw new ArgumentException(
                $"Bore radius ({input.BoreRadius}) is too large; it must fit inside the block (max {maxBoreRadius:F3}).",
                nameof(input.BoreRadius));
        }

        double blockVolume = input.Length * input.Width * input.Height;
        double domeVolume = (2.0 / 3.0) * Math.PI *
                            input.DomeSemiAxisA * input.DomeSemiAxisB * input.DomeSemiAxisC;
        double boreVolume = Math.PI * input.BoreRadius * input.BoreRadius * input.Height;

        double totalVolume = blockVolume + domeVolume - boreVolume;

        return new DomeBlockResult(
            BlockVolume: Math.Round(blockVolume, 6),
            DomeVolume: Math.Round(domeVolume, 6),
            BoreVolume: Math.Round(boreVolume, 6),
            TotalVolume: Math.Round(totalVolume, 6));
    }

    private static void ValidatePositive(double value, string name)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
        {
            throw new ArgumentException($"{name} must be a positive number.", name);
        }
    }
}
