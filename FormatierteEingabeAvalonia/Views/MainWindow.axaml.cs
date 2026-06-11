using Avalonia.Controls;
using Avalonia.Interactivity;
using FormatierteEingabeAvalonia.ViewModels;

namespace FormatierteEingabeAvalonia.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>
    /// "bearbeiten": öffnet den modalen Dialog mit der aktuellen Person.
    /// Das Öffnen eines Fensters ist eine Aufgabe der View – deshalb steht das hier
    /// im Code-Behind und nicht im ViewModel.
    /// </summary>
    private async void OnEditClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm || vm.CurrentPerson is null)
            return;

        // Edit-ViewModel mit der bestehenden Person füllen
        var editVm = new PersonEditViewModel(vm.CurrentPerson);
        var dialog = new PersonEditWindow(editVm);

        // ShowDialog => modal: das Hauptfenster ist gesperrt, bis der Dialog geschlossen wird
        var saved = await dialog.ShowDialog<bool>(this);

        if (saved)
        {
            // Werte wurden direkt in die bestehende Person geschrieben -> Anzeige aktualisieren
            vm.RefreshCurrent();
        }
    }

    /// <summary>
    /// "Neu": öffnet denselben Dialog leer, um eine neue Person zu erfassen.
    /// </summary>
    private async void OnNewClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm)
            return;

        var editVm = new PersonEditViewModel();
        var dialog = new PersonEditWindow(editVm);

        var saved = await dialog.ShowDialog<bool>(this);

        if (saved && editVm.ResultPerson is not null)
        {
            vm.AddPersonAndNavigate(editVm.ResultPerson);
        }
    }
}
