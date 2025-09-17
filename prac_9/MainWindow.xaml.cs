using System;
using System.ComponentModel;
using System.Windows;

namespace BackgroundWorkerApp;

public partial class MainWindow : Window
{
  private readonly BackgroundWorker aWorker = new();

  public MainWindow()
  {
    InitializeComponent();
    aWorker.WorkerSupportsCancellation = true;
    aWorker.WorkerReportsProgress = true;
    aWorker.DoWork += AWorker_DoWork;
    aWorker.ProgressChanged += AWorker_ProgressChanged;
    aWorker.RunWorkerCompleted += AWorker_RunWorkerCompleted;
  }

  private void AWorker_DoWork(object? sender, DoWorkEventArgs e)
  {
    for (int i = 0; i <= 50; i++)
    {
      if (aWorker.CancellationPending)
      {
        e.Cancel = true;
        return;
      }

      // Имитация работы
      for (int j = 0; j < 10_000_000; j++) { }

      aWorker.ReportProgress(i);
    }
  }

  private void AWorker_ProgressChanged(object? sender, ProgressChangedEventArgs e)
  {
    labelCycles.Content = "Cycles: " + e.ProgressPercentage;
  }

  private void AWorker_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
  {
    buttonStart.IsEnabled = true;
    buttonCancel.IsEnabled = false;

    if (e.Cancelled)
      labelStatus.Content = "Run Cancelled";
    else
      labelStatus.Content = "Run Completed";

    // Отписка от событий и освобождение ресурсов
    aWorker.DoWork -= AWorker_DoWork;
    aWorker.ProgressChanged -= AWorker_ProgressChanged;
    aWorker.RunWorkerCompleted -= AWorker_RunWorkerCompleted;
    aWorker.Dispose();
  }

  private void ButtonStart_Click(object sender, RoutedEventArgs e)
  {
    buttonStart.IsEnabled = false;
    buttonCancel.IsEnabled = true;
    labelStatus.Content = "";
    aWorker.RunWorkerAsync();
  }

  private void ButtonCancel_Click(object sender, RoutedEventArgs e)
  {
    if (aWorker.IsBusy)
      aWorker.CancelAsync();
  }
}
