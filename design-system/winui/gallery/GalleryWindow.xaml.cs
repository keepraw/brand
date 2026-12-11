using System;
using System.Linq;
using Microsoft.UI.System;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.UI.ViewManagement;

namespace Keepraw.Gallery;

public sealed partial class GalleryWindow : Window
{
    private readonly SvgImageSource lightLogo = new(new Uri("ms-appx:///Assets/keepraw-lockup-light.svg"));
    private readonly SvgImageSource darkLogo = new(new Uri("ms-appx:///Assets/keepraw-lockup-dark.svg"));
    private readonly ThemeSettings themeSettings;
    private static readonly string[] References = ["KR-001", "KR-002", "KR-003"];

    public GalleryWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(Chrome);
        Root.Loaded += (_, _) =>
        {
            UpdateTitleBar();
            SizeCaptionInset();
            Root.XamlRoot.Changed += (_, _) => SizeCaptionInset();
        };
        Root.ActualThemeChanged += (_, _) => UpdateTitleBar();
        themeSettings = ThemeSettings.CreateForWindowId(AppWindow.Id);
        themeSettings.Changed += OnContrastChanged;
        Closed += (_, _) => themeSettings.Changed -= OnContrastChanged;
        ThemePicker.SelectionChanged += (_, _) => Root.RequestedTheme = ThemePicker.SelectedIndex switch
        {
            0 => ElementTheme.Light,
            1 => ElementTheme.Dark,
            _ => ElementTheme.Default
        };
        Navigation.SelectionChanged += (_, args) => CurrentPage.Text = (string)((NavigationViewItem)args.SelectedItem).Content;
    }

    private void OnContrastChanged(ThemeSettings sender, object args) => DispatcherQueue.TryEnqueue(UpdateTitleBar);

    private void SizeCaptionInset() => CaptionInset.Width = new GridLength(AppWindow.TitleBar.RightInset / Root.XamlRoot.RasterizationScale);

    private void UpdateTitleBar()
    {
        bool dark = Root.ActualTheme == ElementTheme.Dark;
        if (themeSettings.HighContrast)
        {
            var background = new UISettings().GetColorValue(UIColorType.Background);
            dark = (299 * background.R + 587 * background.G + 114 * background.B) < 128000;
        }
        Logo.Source = dark ? darkLogo : lightLogo;
        AppWindow.TitleBar.PreferredTheme = dark ? TitleBarTheme.Dark : TitleBarTheme.Light;
    }

    private void SuggestRecords(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            sender.ItemsSource = References.Where(id => id.Contains(sender.Text, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    private void ResetExample(object sender, RoutedEventArgs args)
    {
        Records.SelectedIndex = 0;
        ActionStatus.Text = "已重置筛选，当前显示全部记录。";
    }

    private void ApplyExample(object sender, RoutedEventArgs args)
    {
        Records.SelectedIndex = 0;
        ActionStatus.Text = "已选中待复核记录 KR-001。";
    }

    private void NextExample(object sender, RoutedEventArgs args)
    {
        Records.SelectedIndex = (Records.SelectedIndex + 1) % Records.Items.Count;
        ActionStatus.Text = $"当前记录 {References[Records.SelectedIndex]}";
    }

    private void ShowRecords(object sender, RoutedEventArgs args) => Records.StartBringIntoView();

    private void ShowContextMenu(object sender, RoutedEventArgs args) => ContextArea.ContextFlyout.ShowAt(ContextArea);

    private ContentDialog CreateDialog(string title, string text) => new()
    {
        XamlRoot = Root.XamlRoot,
        RequestedTheme = Root.ActualTheme,
        Title = title,
        Content = text,
        CloseButtonText = "关闭"
    };

    private async void ShowEvidence(object sender, RoutedEventArgs args)
    {
        var dialog = CreateDialog("原始凭证", "KR-001,2026-12-08,CNY,268.00");
        await dialog.ShowAsync();
    }

    private async void OpenDialog(object sender, RoutedEventArgs args)
    {
        var dialog = CreateDialog("标记排除这条记录？", "记录 KR-001 将标记为已排除，原始凭证会保留。");
        dialog.PrimaryButtonText = "标记排除";
        dialog.PrimaryButtonStyle = (Style)Application.Current.Resources["KrDangerButtonStyle"];
        dialog.CloseButtonText = "取消";
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            ActionStatus.Text = "记录 KR-001 已标记为排除。";
    }
}
