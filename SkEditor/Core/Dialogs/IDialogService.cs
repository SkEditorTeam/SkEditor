using System;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using SkEditor.Core.Dialogs.Models;

namespace SkEditor.Core.Dialogs;

/// <summary>
///     Service for displaying dialogs to the user.
/// </summary>
public interface IDialogService
{
    /// <summary>
    ///     Displays a dialog to the user and returns the result.
    /// </summary>
    Task<DialogResult> ShowDialogAsync(Dialog dialog);
    
    /// <summary>
    ///    Displays a dialog to the user and returns the result. The work function is executed while the dialog is open.
    /// </summary>
    Task<DialogResult> RunDialogAsync(Dialog dialog, Func<CancellationToken, Task> work);

    /// <summary>
    ///    Checks if there is any open dialog in the given top level window.
    /// </summary>
    bool HasOpenDialog(TopLevel topLevel);
    
    /// <summary>
    ///    Checks if there is any open dialog in the application.
    /// </summary>
    bool IsAnyDialogOpen { get; }
}