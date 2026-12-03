using System.Windows;
using System.Windows.Controls;
using NAudio.CoreAudioApi;

namespace SoundControl;

public partial class MainWindow : Window
{
    private readonly MMDeviceEnumerator enumerator = new();
    private List<(string Id, string Name)> outputs = new();
    private List<(string Id, string Name)> inputs = new();
    private bool loading = true;

    public MainWindow()
    {
        InitializeComponent();
        LoadTheme();
        RefreshLists();
    }


    private void RefreshLists()
    {
        loading = true;
        try
        {
            outputs = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
                .Select(d => (d.ID, d.FriendlyName)).ToList();
            inputs = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active)
                .Select(d => (d.ID, d.FriendlyName)).ToList();

            OutputCombo.ItemsSource = outputs.Select(d => d.Name).ToList();
            InputCombo.ItemsSource = inputs.Select(d => d.Name).ToList();

            string defOut = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia).ID;
            string defIn = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications).ID;
            OutputCombo.SelectedIndex = Math.Max(0, outputs.FindIndex(d => d.Id == defOut));
            InputCombo.SelectedIndex = Math.Max(0, inputs.FindIndex(d => d.Id == defIn));
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        loading = false;
        LoadOutput();
        LoadInput();
    }

    private void LoadOutput()
    {
        if (OutputCombo.SelectedIndex < 0) return;
        loading = true;
        try
        {
            using var dev = enumerator.GetDevice(outputs[OutputCombo.SelectedIndex].Id);
            OutputSlider.Value = dev.AudioEndpointVolume.MasterVolumeLevelScalar * 100;
            OutputSlider.IsEnabled = true;
        }
        catch { OutputSlider.IsEnabled = false; }
        loading = false;
    }

    private void LoadInput()
    {
        if (InputCombo.SelectedIndex < 0) return;
        loading = true;
        try
        {
            using var dev = enumerator.GetDevice(inputs[InputCombo.SelectedIndex].Id);
            var vol = dev.AudioEndpointVolume;
            InputSlider.Value = vol.MasterVolumeLevelScalar * 100;
            MuteCheck.IsChecked = vol.Mute;
            InputSlider.IsEnabled = MuteCheck.IsEnabled = true;
        }
        catch { InputSlider.IsEnabled = MuteCheck.IsEnabled = false; }
        loading = false;
    }

    private void OutputCombo_SelectionChanged(object s, SelectionChangedEventArgs e)
    {
        if (loading || OutputCombo.SelectedIndex < 0) return;
        try { AudioSwitcher.SetDefault(outputs[OutputCombo.SelectedIndex].Id); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        LoadOutput();
    }

    private void InputCombo_SelectionChanged(object s, SelectionChangedEventArgs e)
    {
        if (loading || InputCombo.SelectedIndex < 0) return;
        try { AudioSwitcher.SetDefault(inputs[InputCombo.SelectedIndex].Id); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
        LoadInput();
    }

    private void OutputSlider_ValueChanged(object s, RoutedPropertyChangedEventArgs<double> e)
    {
        if (loading || OutputCombo.SelectedIndex < 0) return;
        try
        {
            using var dev = enumerator.GetDevice(outputs[OutputCombo.SelectedIndex].Id);
            dev.AudioEndpointVolume.MasterVolumeLevelScalar = (float)Math.Clamp(e.NewValue / 100, 0, 1);
        }
        catch { /* الجهاز ما يدعم تغيير المستوى */ }
    }

    private void InputSlider_ValueChanged(object s, RoutedPropertyChangedEventArgs<double> e)
    {
        if (loading || InputCombo.SelectedIndex < 0) return;
        try
        {
            using var dev = enumerator.GetDevice(inputs[InputCombo.SelectedIndex].Id);
            dev.AudioEndpointVolume.MasterVolumeLevelScalar = (float)Math.Clamp(e.NewValue / 100, 0, 1);
        }
        catch { /* الجهاز ما يدعم تغيير المستوى */ }
    }

    private void MuteCheck_Changed(object s, RoutedEventArgs e)
    {
        if (loading || InputCombo.SelectedIndex < 0) return;
        try
        {
            using var dev = enumerator.GetDevice(inputs[InputCombo.SelectedIndex].Id);
            dev.AudioEndpointVolume.Mute = MuteCheck.IsChecked == true;
        }
        catch { }
    }

    private bool isDark;
    private static readonly string ThemeFile = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SoundControl", "theme.txt");

    private void LoadTheme()
    {
        try
        {
            if (System.IO.File.Exists(ThemeFile))
                isDark = System.IO.File.ReadAllText(ThemeFile).Trim() == "dark";
            else
            {
                var v = Microsoft.Win32.Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                    "AppsUseLightTheme", 1);
                isDark = v is int i && i == 0;
            }
        }
        catch { }
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        Application.Current.ThemeMode = isDark ? ThemeMode.Dark : ThemeMode.Light;
        Resources["BgBrush"] = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(isDark ? "#202020" : "#F3F3F3"));
        Resources["CardBrush"] = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(isDark ? "#2D2D2D" : "#FFFFFF"));
        Resources["TextBrush"] = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(isDark ? "#FFFFFF" : "#1A1A1A"));
        Resources["SubBrush"] = new System.Windows.Media.SolidColorBrush(
            (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(isDark ? "#A0A0A0" : "#6B6B6B"));
        ThemeBtn.Content = isDark ? "☀️" : "🌙";
    }

    private void ThemeBtn_Click(object s, RoutedEventArgs e)
    {
        isDark = !isDark;
        ApplyTheme();
        try
        {
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ThemeFile)!);
            System.IO.File.WriteAllText(ThemeFile, isDark ? "dark" : "light");
        }
        catch { }
    }

}
