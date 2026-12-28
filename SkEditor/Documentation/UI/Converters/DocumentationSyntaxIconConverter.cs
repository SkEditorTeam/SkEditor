using System;
using System.Globalization;
using Avalonia.Data.Converters;
using FluentIcons.Common;
using SkEditor.Documentation.Models;

namespace SkEditor.Documentation.UI.Converters;

public class DocumentationSyntaxIconConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DocumentationSyntaxType type)
        {
            return Symbol.QuestionCircle;
        }

        Symbol symbol = type switch
        {
            DocumentationSyntaxType.All => Symbol.Apps,
            DocumentationSyntaxType.Event => Symbol.Flash,
            DocumentationSyntaxType.Effect => Symbol.Wand,
            DocumentationSyntaxType.Expression => Symbol.BracesVariable,
            DocumentationSyntaxType.Condition => Symbol.ShieldQuestion,
            DocumentationSyntaxType.Type => Symbol.Tag,
            DocumentationSyntaxType.Structure => Symbol.Organization,
            DocumentationSyntaxType.Section => Symbol.AlignLeft,
            DocumentationSyntaxType.Function => Symbol.MathFormula,
            _ => Symbol.QuestionCircle
        };

        return symbol;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}