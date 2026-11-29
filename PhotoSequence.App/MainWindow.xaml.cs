using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PhotoSequence.App.ViewModels;

namespace PhotoSequence.App;

public partial class MainWindow : Window
{
    private Point _dragStartPoint;
    private PhotoTileViewModel? _draggedPhoto;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void PhotoList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragStartPoint = e.GetPosition(PhotoList);

        var container = ItemsControl.ContainerFromElement(PhotoList, e.OriginalSource as DependencyObject) as ListBoxItem;

        _draggedPhoto = container?.DataContext as PhotoTileViewModel;
    }

    private void PhotoList_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed || _draggedPhoto is null)
            return;

        var currentPosition = e.GetPosition(PhotoList);

        var horizontalMovement = Math.Abs(currentPosition.X - _dragStartPoint.X);

        var verticalMovement = Math.Abs(currentPosition.Y - _dragStartPoint.Y);

        if (horizontalMovement < SystemParameters.MinimumHorizontalDragDistance &&
            verticalMovement < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        try
        {
            var data = new DataObject(
                typeof(PhotoTileViewModel),
                _draggedPhoto);

            DragDrop.DoDragDrop(PhotoList, data, DragDropEffects.Move);
        }
        finally
        {
            _draggedPhoto = null;
        }
    }

    private void PhotoList_DragOver(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(PhotoTileViewModel)))
        {
            e.Effects = DragDropEffects.None;
            return;
        }

        var draggedPhoto = e.Data.GetData(typeof(PhotoTileViewModel)) as PhotoTileViewModel;

        var container = ItemsControl.ContainerFromElement(
            PhotoList,
            e.OriginalSource as DependencyObject) as ListBoxItem;

        if (draggedPhoto is null || container is null)
        {
            e.Effects = DragDropEffects.Move;
            return;
        }

        var targetPhoto = container.DataContext as PhotoTileViewModel;

        if (targetPhoto is null || targetPhoto == draggedPhoto)
        {
            e.Effects = DragDropEffects.Move;
            return;
        }

        var targetIndex = PhotoList.Items.IndexOf(targetPhoto);

        var position = e.GetPosition(container);

        // Decide whether to insert before or after the target tile.
        var insertAfter = position.X > container.ActualWidth / 2;

        if (insertAfter)
            targetIndex++;

        var viewModel = (MainViewModel)DataContext;

        var currentIndex = viewModel.Photos.IndexOf(draggedPhoto);

        // Account for the item being removed before it is inserted.
        if (currentIndex < targetIndex)
            targetIndex--;

        targetIndex = Math.Clamp(targetIndex, 0, viewModel.Photos.Count - 1);

        viewModel.MovePhoto(draggedPhoto, targetIndex);

        e.Effects = DragDropEffects.Move;
        e.Handled = true;
    }

    private void PhotoList_Drop(object sender, DragEventArgs e)
    {
        e.Handled = true;
    }
}