using System.Windows;
using System.Windows.Media;

namespace tetris;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ApplyDarkTheme();
    }

    public static void ApplyDarkTheme()
    {
        var res = Current.Resources;
        res["AppBackground"]    = new SolidColorBrush(Color.FromRgb(15,  15,  30));
        res["CardBackground"]   = new SolidColorBrush(Color.FromRgb(26,  26,  50));
        res["PrimaryText"]      = new SolidColorBrush(Colors.White);
        res["SecondaryText"]    = new SolidColorBrush(Color.FromRgb(140, 140, 180));
        res["AccentColor"]      = new SolidColorBrush(Color.FromRgb(99,  102, 241));
        res["ButtonBackground"] = new SolidColorBrush(Color.FromRgb(55,  58,  140));
        res["ButtonHover"]      = new SolidColorBrush(Color.FromRgb(79,  82,  180));
        res["BorderColor"]      = new SolidColorBrush(Color.FromRgb(45,  45,  80));
        res["EmptyCell"]        = new SolidColorBrush(Color.FromRgb(20,  20,  40));
    }

    public static void ApplyLightTheme()
    {
        var res = Current.Resources;
        res["AppBackground"]    = new SolidColorBrush(Color.FromRgb(240, 240, 255));
        res["CardBackground"]   = new SolidColorBrush(Colors.White);
        res["PrimaryText"]      = new SolidColorBrush(Color.FromRgb(20,  20,  50));
        res["SecondaryText"]    = new SolidColorBrush(Color.FromRgb(110, 110, 150));
        res["AccentColor"]      = new SolidColorBrush(Color.FromRgb(99,  102, 241));
        res["ButtonBackground"] = new SolidColorBrush(Color.FromRgb(99,  102, 241));
        res["ButtonHover"]      = new SolidColorBrush(Color.FromRgb(79,  82,  210));
        res["BorderColor"]      = new SolidColorBrush(Color.FromRgb(200, 200, 230));
        res["EmptyCell"]        = new SolidColorBrush(Color.FromRgb(220, 220, 240));
    }
}