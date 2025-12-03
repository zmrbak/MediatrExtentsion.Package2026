using Microsoft.VisualStudio.PlatformUI;
using System.Windows;

namespace MediatrExtentsion.Package2026.View;

public partial class MediatrMessageSettingsWindow : DialogWindow
{
    public MediatrMessageSettingsWindow()
    {
        InitializeComponent();
    }
    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
