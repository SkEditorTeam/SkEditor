using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Controls.Primitives;
using Microsoft.Extensions.DependencyInjection;
using SkEditor.Windowing.UI;
using SkEditor.Workspace.Tabs.Templates;

namespace SkEditor.Workspace.Tabs.UI;

public partial class MainTabView : UserControl
{
    private GridLength _savedSplitWidth = new(1, GridUnitType.Star);
    private TabViewModelBase? _draggedTab;
    private FATabView? _draggedSource;
    private bool _droppedOnOtherStrip;

    public MainTabView()
    {
        InitializeComponent();
        InitializeComponentState();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is not MainWindowViewModel vm)
        {
            return;
        }

        vm.PropertyChanged += OnViewModelPropertyChanged;
        UpdateSplitState(vm.IsSplitActive);
    }

    private void InitializeComponentState()
    {
        TabViewLocator locator = App.Services.GetRequiredService<TabViewLocator>();
        TabView.DataTemplates.Add(locator);
        SplitTabView.DataTemplates.Add(locator);

        Splitter.DragCompleted += (_, _) =>
        {
            if (TabGrid.ColumnDefinitions.Count < 3)
            {
                return;
            }

            _savedSplitWidth = TabGrid.ColumnDefinitions[2].Width;
        };


        TabView.TabDragStarting += OnTabDragStarting;
        SplitTabView.TabDragStarting += OnTabDragStarting;
        TabView.TabStripDragOver += OnTabStripDragOver;
        SplitTabView.TabStripDragOver += OnTabStripDragOver;
        TabView.TabStripDrop += OnTabStripDrop;
        SplitTabView.TabStripDrop += OnTabStripDrop;
        TabView.TabDragCompleted += OnTabDragDrop;
        SplitTabView.TabDragCompleted += OnTabDragDrop;
        TabView.AddHandler(DragDrop.DragOverEvent, OnTabViewTunnelDragOver, RoutingStrategies.Tunnel);
        SplitTabView.AddHandler(DragDrop.DragOverEvent, OnTabViewTunnelDragOver, RoutingStrategies.Tunnel);
        TabView.AddHandler(DragDrop.DropEvent, OnTabViewTunnelDrop, RoutingStrategies.Tunnel);
        SplitTabView.AddHandler(DragDrop.DropEvent, OnTabViewTunnelDrop, RoutingStrategies.Tunnel);

        if (DataContext is MainWindowViewModel mainVm)
        {
            UpdateSplitState(mainVm.IsSplitActive);
        }
    }

    private void OnTabDragStarting(FATabView source, FATabViewTabDragStartingEventArgs e)
    {
        e.Data.RequestedOperation = DragDropEffects.Move;
        _draggedTab = e.Tab?.DataContext as TabViewModelBase;
        _draggedSource = source;
        _droppedOnOtherStrip = false;
    }

    private static void OnTabStripDragOver(object? sender, DragEventArgs e)
    {
        e.DragEffects = DragDropEffects.Move;
        e.Handled = true;
    }

    private void OnTabStripDrop(object? sender, DragEventArgs e)
    {
        if (sender is not FATabView target ||
            _draggedTab is not { } tabVm ||
            _draggedSource is null ||
            target == _draggedSource ||
            DataContext is not MainWindowViewModel mainVm ||
            !mainVm.IsSplitActive)
        {
            return;
        }

        _droppedOnOtherStrip = true;
        e.DragEffects = DragDropEffects.Move;
        e.Handled = true;

        int insertIndex = GetInsertIndex(target, e);

        FATabView source = _draggedSource;
        Dispatcher.InvokeAsync(() =>
        {
            if (source.Name == nameof(TabView))
            {
                mainVm.SplitTab(tabVm, insertIndex);
            }
            else
            {
                mainVm.MergeTab(tabVm, insertIndex);
            }
        });
    }

    private void OnTabDragDrop(FATabView source, FATabViewTabDragCompletedEventArgs e)
    {
        TabViewModelBase? tabVm = e.Tab?.DataContext as TabViewModelBase ?? _draggedTab;
        bool alreadyMoved = _droppedOnOtherStrip;

        _draggedTab = null;
        _draggedSource = null;
        _droppedOnOtherStrip = false;

        if (alreadyMoved || tabVm is null || DataContext is not MainWindowViewModel mainVm || !mainVm.IsSplitActive)
        {
            return;
        }

        if (e.DropResult != DragDropEffects.None)
        {
            return;
        }

        Dispatcher.InvokeAsync(() =>
        {
            if (source.Name == nameof(TabView))
            {
                mainVm.SplitTab(tabVm);
            }
            else
            {
                mainVm.MergeTab(tabVm);
            }
        });
    }

    private void OnTabViewTunnelDragOver(object? sender, DragEventArgs e)
    {
        if (_draggedTab is null || sender is not FATabView target ||
            DataContext is not MainWindowViewModel mainVm || !mainVm.IsSplitActive)
        {
            return;
        }

        if (e.Source is Visual v && v.FindAncestorOfType<FATabViewListView>(true) != null)
        {
            return;
        }

        e.DragEffects = target != _draggedSource ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
    }

    private void OnTabViewTunnelDrop(object? sender, DragEventArgs e)
    {
        if (_draggedTab is not { } tabVm || _draggedSource is null || sender is not FATabView target ||
            DataContext is not MainWindowViewModel mainVm || !mainVm.IsSplitActive)
        {
            return;
        }

        if (e.Source is Visual v && v.FindAncestorOfType<FATabViewListView>(true) != null)
        {
            return;
        }

        e.Handled = true;
        if (target == _draggedSource)
        {
            e.DragEffects = DragDropEffects.None;
            return;
        }

        _droppedOnOtherStrip = true;
        e.DragEffects = DragDropEffects.Move;
        FATabView source = _draggedSource;

        Dispatcher.InvokeAsync(() =>
        {
            if (source.Name == nameof(TabView))
            {
                mainVm.SplitTab(tabVm);
            }
            else
            {
                mainVm.MergeTab(tabVm);
            }
        });
    }

    private static int GetInsertIndex(FATabView target, DragEventArgs e)
    {
        int count = target.TabItems.Count;
        for (int i = 0; i < count; i++)
        {
            if (target.ContainerFromIndex(i) is not FATabViewItem item)
            {
                continue;
            }

            if (e.GetPosition(item).X < item.Bounds.Width * 0.5)
            {
                return i;
            }
        }

        return count;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainWindowViewModel.IsSplitActive) && DataContext is MainWindowViewModel vm)
        {
            UpdateSplitState(vm.IsSplitActive);
        }
    }

    private void UpdateSplitState(bool isActive)
    {
        if (TabGrid.ColumnDefinitions.Count < 3)
        {
            return;
        }

        ColumnDefinition? splitterCol = TabGrid.ColumnDefinitions[1];
        ColumnDefinition? splitCol = TabGrid.ColumnDefinitions[2];

        if (splitCol == null || splitterCol == null)
        {
            return;
        }

        if (isActive)
        {
            splitCol.Width = _savedSplitWidth;
            splitCol.MinWidth = 300;
            splitterCol.Width = GridLength.Auto;
        }
        else
        {
            if (splitCol.Width.Value > 0)
            {
                _savedSplitWidth = splitCol.Width;
            }

            splitCol.MinWidth = 0;
            splitCol.Width = new GridLength(0);
            splitterCol.Width = new GridLength(0);
        }
    }
}