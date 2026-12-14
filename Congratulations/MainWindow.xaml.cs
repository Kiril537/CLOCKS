
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace Congratulations
{
    public partial class MainWindow : Window
    {
        private Process blockerProcess;

        public MainWindow()
        {
            InitializeComponent();

            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            StartBlocker();

            string videoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "video.mp4"
            );

            if (!File.Exists(videoPath))
            {
                MessageBox.Show("Не найден файл video.mp4");
                Close();
                return;
            }

            try
            {
                Player.Source = new Uri(videoPath);
                Player.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка видео: " + ex.Message);
                Close();
            }
        }

        private void StartBlocker()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            string script = Path.Combine(folder, "blocker.ahk");

            string[] possiblePaths =
            {
                @"C:\Program Files\AutoHotkey\v2\AutoHotkey64.exe",
                @"C:\Program Files\AutoHotkey\v2\AutoHotkey.exe"
            };

            if (!File.Exists(script))
                return;

            foreach (string ahk in possiblePaths)
            {
                if (File.Exists(ahk))
                {
                    try
                    {
                        blockerProcess = Process.Start(
                            new ProcessStartInfo
                            {
                                FileName = ahk,
                                Arguments = "\"" + script + "\"",
                                UseShellExecute = false
                            }
                        );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Не удалось запустить AutoHotkey: " + ex.Message
                        );
                    }

                    return;
                }
            }

            MessageBox.Show(
                "AutoHotkey v2 не найден. Приложение продолжит работу без него."
            );
        }

        private void Player_MediaEnded(object sender, RoutedEventArgs e)
        {
            Player.Stop();
            Player.Visibility = Visibility.Collapsed;

            PasswordScreen.Visibility = Visibility.Visible;
            PasswordInput.Focus();
        }

        private void Player_MediaFailed(
            object sender,
            System.Windows.ExceptionRoutedEventArgs e)
        {
            MessageBox.Show("Ошибка воспроизведения видео.");
            Close();
        }

        private void PasswordInput_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            string password = PasswordInput.Password;

            if (password == "1488")
            {
                Close();
                return;
            }

            if (password.Length == 4)
            {
                Message.Text = "НЕВЕРНЫЙ ПАРОЛЬ";
                PasswordInput.Clear();
            }
            else
            {
                Message.Text = "";
            }
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Close();
            }
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            try
            {
                Player.Stop();

                if (blockerProcess != null &&
                    !blockerProcess.HasExited)
                {
                    blockerProcess.Kill();
                    blockerProcess.Dispose();
                }
            }
            catch
            {
                // Процесс уже завершён.
            }
        }
    }
}
