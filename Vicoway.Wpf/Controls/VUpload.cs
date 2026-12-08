using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Microsoft.Win32;

namespace Vicoway.Wpf.Controls;

public class VUpload : Control
{
    public static readonly DependencyProperty MultipleProperty =
        DependencyProperty.Register(nameof(Multiple), typeof(bool), typeof(VUpload),
            new FrameworkPropertyMetadata(false));

    public static readonly DependencyProperty AcceptProperty =
        DependencyProperty.Register(nameof(Accept), typeof(string), typeof(VUpload),
            new FrameworkPropertyMetadata(string.Empty));

    public static readonly DependencyProperty LimitProperty =
        DependencyProperty.Register(nameof(Limit), typeof(int), typeof(VUpload),
            new FrameworkPropertyMetadata(0));

    public static readonly DependencyProperty DisabledProperty =
        DependencyProperty.Register(nameof(Disabled), typeof(bool), typeof(VUpload),
            new FrameworkPropertyMetadata(false, OnDisabledChanged));

    public static readonly DependencyProperty AutoUploadProperty =
        DependencyProperty.Register(nameof(AutoUpload), typeof(bool), typeof(VUpload),
            new FrameworkPropertyMetadata(true, OnAutoUploadChanged));

    public static readonly DependencyProperty ShowFileListProperty =
        DependencyProperty.Register(nameof(ShowFileList), typeof(bool), typeof(VUpload),
            new FrameworkPropertyMetadata(true));

    public static readonly DependencyProperty DragProperty =
        DependencyProperty.Register(nameof(Drag), typeof(bool), typeof(VUpload),
            new FrameworkPropertyMetadata(false, OnDragChanged));

    public static readonly DependencyPropertyKey IsDragOverProperty =
        DependencyProperty.RegisterReadOnly(nameof(IsDragOver), typeof(bool), typeof(VUpload),
            new FrameworkPropertyMetadata(false));

    private static readonly Dictionary<string, string[]> MimeExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["image/*"] = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".tif", ".tiff" },
            ["audio/*"] = new[] { ".mp3", ".wav", ".flac", ".aac", ".m4a", ".ogg", ".wma" },
            ["video/*"] = new[] { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".webm", ".mpeg" },
            ["image/jpeg"] = new[] { ".jpg", ".jpeg" },
            ["image/png"] = new[] { ".png" },
            ["image/gif"] = new[] { ".gif" },
            ["image/bmp"] = new[] { ".bmp" },
            ["image/webp"] = new[] { ".webp" },
            ["application/pdf"] = new[] { ".pdf" },
            ["text/*"] = new[] { ".txt", ".csv", ".md", ".log", ".json", ".xml", ".html", ".htm" },
            ["text/plain"] = new[] { ".txt" },
            ["text/csv"] = new[] { ".csv" },
            ["application/json"] = new[] { ".json" },
            ["application/zip"] = new[] { ".zip" },
            ["application/msword"] = new[] { ".doc" },
            ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"] = new[] { ".docx" },
            ["application/vnd.ms-excel"] = new[] { ".xls" },
            ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"] = new[] { ".xlsx" }
        };

    private int _dragEnterCount;
    private int _uploadQueueRunning;
    private Border? _dropArea;
    private Button? _chooseButton;

    public VUpload()
    {
        Files = new ObservableCollection<VUploadFile>();
        RemoveCommand = new RemoveFileCommand(this);
    }

    static VUpload()
    {
        ThemeManager.EnsureInitialized();
        DefaultStyleKeyProperty.OverrideMetadata(typeof(VUpload),
            new FrameworkPropertyMetadata(typeof(VUpload)));
    }

    public bool Multiple
    {
        get => (bool)GetValue(MultipleProperty);
        set => SetValue(MultipleProperty, value);
    }

    public string Accept
    {
        get => (string)GetValue(AcceptProperty);
        set => SetValue(AcceptProperty, value);
    }

    public int Limit
    {
        get => (int)GetValue(LimitProperty);
        set => SetValue(LimitProperty, value);
    }

    public bool Disabled
    {
        get => (bool)GetValue(DisabledProperty);
        set => SetValue(DisabledProperty, value);
    }

    public bool AutoUpload
    {
        get => (bool)GetValue(AutoUploadProperty);
        set => SetValue(AutoUploadProperty, value);
    }

    public bool ShowFileList
    {
        get => (bool)GetValue(ShowFileListProperty);
        set => SetValue(ShowFileListProperty, value);
    }

    public bool Drag
    {
        get => (bool)GetValue(DragProperty);
        set => SetValue(DragProperty, value);
    }

    public bool IsDragOver => (bool)GetValue(IsDragOverProperty.DependencyProperty);

    public ObservableCollection<VUploadFile> Files { get; }

    public Func<VUploadFile, Task>? UploadHandler { get; set; }

    public ICommand RemoveCommand { get; }

    public event EventHandler<VUploadFile>? FileAdded;

    public event EventHandler<VUploadFile>? FileRemoved;

    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);

        if (Style == null && !(TryFindResource(typeof(VUpload)) is Style))
        {
            var theme = new ResourceDictionary
            {
                Source = new Uri(
                    "pack://application:,,,/Vicoway.Wpf;component/Themes/VUpload.xaml",
                    UriKind.Absolute)
            };
            Resources.MergedDictionaries.Add(theme);
            if (theme.Contains(typeof(VUpload)) && theme[typeof(VUpload)] is Style style)
                Style = style;
        }
    }

    private static void OnAutoUploadChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        if ((bool)e.NewValue)
            ((VUpload)sender).StartUploadQueue();
    }

    private static void OnDisabledChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var upload = (VUpload)sender;
        if ((bool)e.NewValue)
            upload.ResetDragState();
        else
            upload.StartUploadQueue();
    }

    private static void OnDragChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
        ((VUpload)sender).ResetDragState();

    public override void OnApplyTemplate()
    {
        if (_chooseButton is not null)
            _chooseButton.Click -= ChooseButton_Click;
        if (_dropArea is not null)
        {
            _dropArea.PreviewDragEnter -= DropArea_PreviewDragEnter;
            _dropArea.PreviewDragOver -= DropArea_PreviewDragOver;
            _dropArea.PreviewDragLeave -= DropArea_PreviewDragLeave;
            _dropArea.PreviewDrop -= DropArea_PreviewDrop;
        }

        base.OnApplyTemplate();
        _chooseButton = GetTemplateChild("PART_ChooseButton") as Button;
        if (_chooseButton is not null)
            _chooseButton.Click += ChooseButton_Click;
        _dropArea = GetTemplateChild("DropArea") as Border;
        if (_dropArea is not null)
        {
            _dropArea.PreviewDragEnter += DropArea_PreviewDragEnter;
            _dropArea.PreviewDragOver += DropArea_PreviewDragOver;
            _dropArea.PreviewDragLeave += DropArea_PreviewDragLeave;
            _dropArea.PreviewDrop += DropArea_PreviewDrop;
        }

        ResetDragState();
    }

    private void ChooseButton_Click(object sender, RoutedEventArgs e) => ChooseFiles();

    internal void RemoveFile(VUploadFile file)
    {
        if (Disabled || !IsEnabled || !Files.Remove(file))
            return;

        FileRemoved?.Invoke(this, file);
    }

    private void ChooseFiles()
    {
        if (Disabled || !IsEnabled)
            return;

        try
        {
            var dialog = new OpenFileDialog
            {
                Title = "选择文件",
                Multiselect = Multiple,
                CheckFileExists = true,
                Filter = BuildFilter()
            };

            if (dialog.ShowDialog() == true)
                AddFilesAndUpload(dialog.FileNames);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"VUpload could not open the file dialog: {ex.Message}");
        }
    }

    private void DropArea_PreviewDragOver(object sender, DragEventArgs e)
    {
        e.Handled = true;
        if (!CanAcceptDrop(e.Data))
        {
            e.Effects = DragDropEffects.None;
            return;
        }

        e.Effects = DragDropEffects.Copy;
        SetValue(IsDragOverProperty, true);
    }

    private void DropArea_PreviewDragEnter(object sender, DragEventArgs e)
    {
        if (!CanAcceptDrop(e.Data))
            return;

        _dragEnterCount++;
        e.Handled = true;
        e.Effects = DragDropEffects.Copy;
        SetValue(IsDragOverProperty, true);
    }

    private void DropArea_PreviewDragLeave(object sender, DragEventArgs e)
    {
        _dragEnterCount = Math.Max(0, _dragEnterCount - 1);
        if (_dragEnterCount == 0)
            SetValue(IsDragOverProperty, false);
        e.Handled = true;
    }

    private void DropArea_PreviewDrop(object sender, DragEventArgs e)
    {
        e.Handled = true;
        ResetDragState();
        if (!CanAcceptDrop(e.Data) || e.Data.GetData(DataFormats.FileDrop) is not string[] paths)
            return;

        AddFilesAndUpload(paths);
    }

    private bool CanAcceptDrop(IDataObject data)
    {
        if (Disabled || !IsEnabled || !Drag)
            return false;

        try
        {
            return data.GetDataPresent(DataFormats.FileDrop, false);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"VUpload could not inspect the drag data: {ex.Message}");
            return false;
        }
    }

    private void ResetDragState()
    {
        _dragEnterCount = 0;
        SetValue(IsDragOverProperty, false);
    }

    private void AddFilesAndUpload(IEnumerable<string> paths)
    {
        if (Disabled || !IsEnabled)
            return;

        var remaining = Limit > 0 ? Math.Max(0, Limit - Files.Count) : int.MaxValue;

        foreach (var path in paths)
        {
            if (remaining <= 0)
                break;
            if (!IsAccepted(path))
                continue;

            try
            {
                var info = new FileInfo(path);
                if (!info.Exists)
                    continue;

                var file = new VUploadFile(info.Name, info.Length) { FilePath = info.FullName };
                Files.Add(file);
                remaining--;
                FileAdded?.Invoke(this, file);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"VUpload could not add '{path}': {ex.Message}");
            }
        }

        if (AutoUpload)
            StartUploadQueue();
    }

    private void StartUploadQueue()
    {
        if (!AutoUpload || Disabled || Interlocked.Exchange(ref _uploadQueueRunning, 1) != 0)
            return;

        _ = UploadQueueAsync();
    }

    private async Task UploadQueueAsync()
    {
        try
        {
            while (AutoUpload && !Disabled)
            {
                var file = Files.FirstOrDefault(item => item.Status == VUploadFile.PendingStatus);
                if (file is null)
                    break;
                await UploadFileAsync(file);
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"VUpload queue stopped unexpectedly: {ex.Message}");
        }
        finally
        {
            Interlocked.Exchange(ref _uploadQueueRunning, 0);
            if (AutoUpload && !Disabled && Files.Any(item => item.Status == VUploadFile.PendingStatus))
                StartUploadQueue();
        }
    }

    private async Task UploadFileAsync(VUploadFile file)
    {
        var handler = UploadHandler;
        await UpdateFileAsync(file, () =>
        {
            file.Status = VUploadFile.UploadingStatus;
            file.Progress = 0;
            file.Error = null;
        });

        try
        {
            if (handler is null)
            {
                foreach (var progress in new[] { 25, 50, 75, 100 })
                {
                    await Task.Delay(60);
                    await UpdateFileAsync(file, () => file.Progress = progress);
                }
            }
            else
            {
                await handler(file);
            }

            await UpdateFileAsync(file, () =>
            {
                file.Progress = 100;
                file.Status = VUploadFile.SuccessStatus;
                file.Error = null;
            });
        }
        catch (Exception ex)
        {
            try
            {
                await UpdateFileAsync(file, () =>
                {
                    file.Status = VUploadFile.FailedStatus;
                    file.Error = ex;
                });
            }
            catch (Exception updateEx)
            {
                Debug.WriteLine($"VUpload could not publish the failure state: {updateEx.Message}");
            }
        }
    }

    private Task UpdateFileAsync(VUploadFile file, Action update)
    {
        if (Dispatcher.CheckAccess())
        {
            update();
            return Task.CompletedTask;
        }

        return Dispatcher.InvokeAsync(update).Task;
    }

    private string[] GetAcceptTokens() => (Accept ?? string.Empty)
        .Split(new[] { ',', ';', ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

    private string BuildFilter()
    {
        var extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var isImage = false;

        foreach (var token in GetAcceptTokens())
        {
            var value = token.Trim();
            if (value.StartsWith('.'))
            {
                if (value.Length > 1)
                    extensions.Add(value);
                continue;
            }

            if (MimeExtensions.TryGetValue(value, out var mapped))
            {
                foreach (var extension in mapped)
                    extensions.Add(extension);
                isImage |= value.StartsWith("image/", StringComparison.OrdinalIgnoreCase);
            }
            else if (value is "*" or "*/*")
            {
                return "所有文件 (*.*)|*.*";
            }
        }

        if (extensions.Count == 0)
            return "所有文件 (*.*)|*.*";

        var patterns = string.Join(";", extensions.Select(extension => $"*{extension}"));
        var label = isImage ? "图片文件" : "指定文件";
        return $"{label} ({patterns})|{patterns}";
    }

    private bool IsAccepted(string path)
    {
        var tokens = GetAcceptTokens();
        if (tokens.Length == 0)
            return true;

        var extension = Path.GetExtension(path);
        var hasKnownRestriction = false;
        foreach (var token in tokens)
        {
            var value = token.Trim();
            if (value is "*" or "*/*")
                return true;
            // 通用二进制类型对应任意扩展名，无法靠扩展名收窄
            if (value.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
                return true;
            if (value.StartsWith('.'))
            {
                hasKnownRestriction = true;
                // 同时支持 .tar.gz 这类多级后缀：整体后缀匹配比只取最后一个扩展名准
                if (extension.Equals(value, StringComparison.OrdinalIgnoreCase) ||
                    path.EndsWith(value, StringComparison.OrdinalIgnoreCase))
                    return true;
                continue;
            }
            if (MimeExtensions.TryGetValue(value, out var extensions))
            {
                hasKnownRestriction = true;
                if (extensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                    return true;
            }
            // 不在内置映射表里的 MIME 类型只靠扩展名无法判断：忽略这个 token，
            // 不能让一个未知类型把其余文件全部拒绝掉
        }

        return !hasKnownRestriction;
    }
}

internal sealed class RemoveFileCommand : ICommand
{
    private readonly VUpload _owner;

    public RemoveFileCommand(VUpload owner) => _owner = owner;

    public event EventHandler? CanExecuteChanged
    {
        add { }
        remove { }
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        if (parameter is VUploadFile file)
            _owner.RemoveFile(file);
    }
}

public class VUploadFile : INotifyPropertyChanged
{
    public const string PendingStatus = "Pending";
    public const string UploadingStatus = "Uploading";
    public const string SuccessStatus = "Success";
    public const string FailedStatus = "Failed";

    private string _status = PendingStatus;
    private int _progress;
    private Exception? _error;

    public VUploadFile(string name, long length)
    {
        Name = name;
        Length = length;
    }

    public string Name { get; }

    public long Length { get; }

    public string SizeText => FormatSize(Length);

    public string? FilePath { get; init; }

    public string Status
    {
        get => _status;
        set
        {
            if (_status == value)
                return;
            _status = value;
            OnPropertyChanged();
        }
    }

    public int Progress
    {
        get => _progress;
        set
        {
            value = Math.Clamp(value, 0, 100);
            if (_progress == value)
                return;
            _progress = value;
            OnPropertyChanged();
        }
    }

    public Exception? Error
    {
        get => _error;
        set
        {
            if (ReferenceEquals(_error, value))
                return;
            _error = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private static string FormatSize(long length)
    {
        if (length < 1024)
            return $"{length} B";

        string[] units = { "KB", "MB", "GB", "TB" };
        double value = length;
        var unit = -1;
        do
        {
            value /= 1024;
            unit++;
        } while (value >= 1024 && unit < units.Length - 1);

        return $"{value:0.##} {units[unit]}";
    }
}

public sealed class VUploadProgressWidthConverter : IMultiValueConverter
{
    public static VUploadProgressWidthConverter Instance { get; } = new();

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length < 2 || values[0] == DependencyProperty.UnsetValue ||
            values[1] == DependencyProperty.UnsetValue || values[1] is not double width ||
            double.IsNaN(width) || double.IsInfinity(width))
            return 0d;

        var progress = System.Convert.ToDouble(values[0], CultureInfo.InvariantCulture);
        return Math.Max(0, Math.Min(100, progress)) / 100 * Math.Max(0, width);
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
