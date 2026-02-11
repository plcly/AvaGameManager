using System;
using Avalonia.Controls;
using AvaGameManager.ViewModels;

namespace AvaGameManager.Views
{
    public partial class GameLaunchWindow : Window
    {
        public GameLaunchWindow()
        {
            InitializeComponent();
        }

        public GameLaunchWindow(GameLaunchViewModel viewModel) : this()
        {
            DataContext = viewModel;
        }

        private void CloseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (DataContext is GameLaunchViewModel viewModel)
            {
                viewModel.CloseWindow();
            }
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            if (DataContext is GameLaunchViewModel viewModel)
            {
                viewModel.CloseWindow();
            }
            base.OnClosed(e);
        }
    }
}