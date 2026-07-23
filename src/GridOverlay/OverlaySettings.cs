using System.IO;
using System.Text.Json;
using System.Windows.Media;

namespace GridOverlay;

public sealed class OverlaySettings
{
    public int AspectRatioIndex { get; set; } = 0;
    public string GridColor { get; set; } = "#00FF00";
    public double LineThickness { get; set; } = 2.0;
    public double LineOpacity { get; set; } = 0.85;
    public bool IsLocked { get; set; }
    public double Left { get; set; } = double.NaN;
    public double Top { get; set; } = double.NaN;
    public double Width { get; set; } = 900;
    public double Height { get; set; } = 600;

    public static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GridOverlay",
        "settings.json");

    public Color ParsedColor
    {
        get
        {
            try { return (Color)ColorConverter.ConvertFromString(GridColor); }
            catch { return Colors.Lime; }
        }
    }

    public static OverlaySettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                return JsonSerializer.Deserialize<OverlaySettings>(File.ReadAllText(SettingsPath)) ?? new OverlaySettings();
            }
        }
        catch { }

        return new OverlaySettings();
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
