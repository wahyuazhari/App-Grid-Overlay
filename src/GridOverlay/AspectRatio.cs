namespace GridOverlay;

public readonly record struct AspectRatio(string Name, double Width, double Height)
{
    public double Value => Width / Height;

    public static readonly AspectRatio[] Presets =
    [
        new("1:1", 1, 1),
        new("4:3", 4, 3),
        new("3:4", 3, 4),
        new("16:9", 16, 9),
        new("9:16", 9, 16),
        new("3:2", 3, 2),
        new("2:3", 2, 3)
    ];
}
