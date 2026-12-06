using System.Collections.Generic;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Messaging;
using SkEditor.Windowing.UI;
using SkEditor.Workspace.Files.Types;
using SkEditor.Workspace.Projects.Messages;
using SkEditor.Workspace.Tabs;

namespace SkEditor.Windowing;

public class DragDropService(IFileTabService fileTabs)
{
    public void AttachDragDropEvents(MainWindow mainWindow)
    {
        mainWindow.AddHandler(DragDrop.DropEvent, OnDragDrop);
    }

    private void OnDragDrop(object? __, DragEventArgs args)
    {
        if (!args.DataTransfer.Contains(DataFormat.File))
        {
            return;
        }

        IEnumerable<IDataTransferItem>? items = args.DataTransfer.GetItems(DataFormat.File);
        if (items is null)
        {
            return;
        }

        foreach (IDataTransferItem dataTransferItem in items)
        {
            IStorageItem? storageItem = dataTransferItem.TryGetFile();
            if (storageItem is null)
            {
                continue;
            }

            string path = storageItem.Path.IsAbsoluteUri 
                ? storageItem.Path.LocalPath 
                : storageItem.Path.OriginalString;

            switch (storageItem)
            {
                case IStorageFile:
                    _ = fileTabs.OpenFileAsync(new LocalFile(path));
                    break;
                case IStorageFolder:
                    WeakReferenceMessenger.Default.Send(new OpenExplorerFolderMessage(path));
                    break;
            }
        }

        args.Handled = true;
    }
}