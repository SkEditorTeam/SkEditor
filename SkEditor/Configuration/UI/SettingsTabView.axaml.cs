using Avalonia.Controls;
using FluentAvalonia.UI.Controls;
using SkEditor.Configuration.Models;

namespace SkEditor.Configuration.UI;

public partial class SettingsTabView : UserControl
{
    public SettingsTabView() => InitializeComponent();
    
    private void NavigationView_OnSelectionChanged(object? sender, FANavigationViewSelectionChangedEventArgs e)
    {
        if (DataContext is SettingsTabViewModel vm && e.SelectedItem is SettingSection section)
        {
            vm.CurrentSection = section;
        }
    }
}