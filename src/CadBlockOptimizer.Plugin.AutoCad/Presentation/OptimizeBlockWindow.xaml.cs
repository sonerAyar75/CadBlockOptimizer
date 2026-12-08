using System.Windows;
using CadBlockOptimizer.Infrastructure.AutoCad.Conversion;
using AcadColorDialog = Autodesk.AutoCAD.Windows.ColorDialog;
using WinFormsDialogResult = System.Windows.Forms.DialogResult;

namespace CadBlockOptimizer.Plugin.AutoCad.Presentation;

/// <summary>
/// The Optimize Block dialog. All state lives in <see cref="OptimizeBlockViewModel"/>;
/// this class only opens the AutoCAD Select Color dialog and validates names on OK.
/// </summary>
public partial class OptimizeBlockWindow : Window
{
    private readonly OptimizeBlockViewModel _viewModel;
    private readonly Func<string, bool> _isValidLayerName;

    /// <summary>Initializes the window.</summary>
    /// <param name="viewModel">The dialog state.</param>
    /// <param name="isValidLayerName">Checks whether a typed layer name is valid in AutoCAD.</param>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public OptimizeBlockWindow(OptimizeBlockViewModel viewModel, Func<string, bool> isValidLayerName)
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        ArgumentNullException.ThrowIfNull(isValidLayerName);

        _viewModel = viewModel;
        _isValidLayerName = isValidLayerName;

        InitializeComponent();
        DataContext = viewModel;
    }

    private void OnSelectColor(object sender, RoutedEventArgs e)
    {
        var dialog = new AcadColorDialog
        {
            Color = AcadColorConverter.ToAcad(_viewModel.SelectedColor.Color),
            IncludeByBlockByLayer = true,
        };

        if (dialog.ShowDialog() == WinFormsDialogResult.OK)
        {
            _viewModel.UseColor(AcadColorConverter.ToDomain(dialog.Color));
        }
    }

    private void OnOk(object sender, RoutedEventArgs e)
    {
        string? invalid = _viewModel.LayerNamesToValidate.FirstOrDefault(name => !_isValidLayerName(name));

        if (invalid is not null)
        {
            System.Windows.MessageBox.Show(
                this,
                $"\"{invalid}\" is not a valid layer name. Layer names cannot contain < > / \\ \" : ; ? * | , = `",
                Title,
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        if (_viewModel.RemoveOverlaps && !_viewModel.TryGetOverlapTolerance(out _))
        {
            System.Windows.MessageBox.Show(
                this,
                $"\"{_viewModel.OverlapTolerance}\" is not a valid tolerance. Enter a positive number, for example 0.000001.",
                Title,
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }
}
