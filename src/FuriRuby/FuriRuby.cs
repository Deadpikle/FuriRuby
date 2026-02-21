using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using System;
using System.Collections.Generic;
using System.Text;

namespace FuriRuby;

[TemplatePart("PART_StackPanel", typeof(StackPanel))]
[TemplatePart("PART_Ruby", typeof(TextBlock))]
[TemplatePart("PART_Text", typeof(TextBlock))]
public class FuriRuby : TemplatedControl
{
    static FuriRuby()
    {
    }

    public FuriRuby()
    {
    }

    public static readonly StyledProperty<Orientation> ItemOrientationProperty =
        AvaloniaProperty.Register<FuriRuby, Orientation>(nameof(ItemOrientation), defaultValue: Orientation.Vertical);

    public Orientation ItemOrientation
    {
        get => GetValue(ItemOrientationProperty);
        set => SetValue(ItemOrientationProperty, value);
    }

    public static readonly StyledProperty<int> ItemSpacingProperty =
        AvaloniaProperty.Register<FuriRuby, int>(nameof(ItemSpacing), defaultValue: 0);

    public int ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    public static readonly StyledProperty<string> RubyTextProperty =
        AvaloniaProperty.Register<FuriRuby, string>(nameof(RubyText), defaultValue: string.Empty);

    public string RubyText
    {
        get => GetValue(RubyTextProperty);
        set => SetValue(RubyTextProperty, value);
    }

    public static readonly StyledProperty<double> RubyFontSizeProperty =
        AvaloniaProperty.Register<FuriRuby, double>(nameof(RubyFontSize), defaultValue: 6.0);

    public double RubyFontSize
    {
        get => GetValue(RubyFontSizeProperty);
        set => SetValue(RubyFontSizeProperty, value);
    }

    public static readonly StyledProperty<FontFamily> RubyFontFamilyProperty =
        AvaloniaProperty.Register<FuriRuby, FontFamily>(nameof(RubyFontSize), defaultValue: FontFamily.Default);

    public FontFamily RubyFontFamily
    {
        get => GetValue(RubyFontFamilyProperty);
        set => SetValue(RubyFontFamilyProperty, value);
    }

    public static readonly StyledProperty<FontWeight> RubyFontWeightProperty =
        AvaloniaProperty.Register<FuriRuby, FontWeight>(nameof(RubyFontWeight), defaultValue: FontWeight.Regular);

    public FontWeight RubyFontWeight
    {
        get => GetValue(RubyFontWeightProperty);
        set => SetValue(RubyFontWeightProperty, value);
    }

    public static readonly StyledProperty<TextAlignment> RubyTextAlignmentProperty =
        AvaloniaProperty.Register<FuriRuby, TextAlignment>(nameof(RubyTextAlignment), defaultValue: TextAlignment.Justify);

    public TextAlignment RubyTextAlignment
    {
        get => GetValue(RubyTextAlignmentProperty);
        set => SetValue(RubyTextAlignmentProperty, value);
    }

    public static readonly StyledProperty<string> TextProperty =
        AvaloniaProperty.Register<FuriRuby, string>(nameof(Text), defaultValue: string.Empty);

    public string Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        // var tb = e.NameScope.Find<TextBlock>("PART_TextBlock");
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
    }
}
