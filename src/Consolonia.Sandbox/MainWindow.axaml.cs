using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

namespace Consolonia.Sandbox
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        private async void OnShowModalClick(object sender, RoutedEventArgs e)
        {
            var modal = new SampleModal();
            string? result = await modal.ShowModalAsync<string?>(this);
            SetResultStatus(result != null);
        }

        private async void OnShowModalClick2(object? sender, RoutedEventArgs e)
        {
            var modal = new SampleModal2();
            bool confirmed = await modal.ShowModalAsync<bool>(this);
            SetResultStatus(confirmed);
        }

        private void SetResultStatus(bool confirmed)
        {
            this.FindControl<TextBlock>("ModalResultText")!.Text =
                confirmed ? SandboxText.ModalConfirmedStatus : SandboxText.ModalCancelledStatus;
        }
    }
}