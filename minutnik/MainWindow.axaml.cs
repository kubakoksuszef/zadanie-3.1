using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private readonly List<string> _history = new();
    private readonly CultureInfo _polish = CultureInfo.GetCultureInfo("pl-PL");
    private int _workSeconds;
    private int _breakSeconds;
    private int _remainingSeconds;
    private int _cycles;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private string? _message;

    public MainWindow()
    {
        InitializeComponent();

        _workSeconds = ReadSeconds(WorkMinutesTextBox.Text);
        _breakSeconds = ReadSeconds(BreakMinutesTextBox.Text);
        _remainingSeconds = _workSeconds;

        // Tylko DispatcherTimer może zmieniać to, co widać w oknie.
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;

        StartPauseButton.Click += (_, _) => ToggleStartPause();
        ResetButton.Click += (_, _) => ResetTimer();
        WorkMinutesTextBox.LostFocus += (_, _) => ApplyDurations();
        BreakMinutesTextBox.LostFocus += (_, _) => ApplyDurations();
        WorkMinutesTextBox.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) ApplyDurations();
        };
        BreakMinutesTextBox.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Enter) ApplyDurations();
        };

        UpdateDisplay();
    }

    private int ReadSeconds(string? text)
    {
        if (!double.TryParse(text, NumberStyles.Float, _polish, out double minutes)
            || minutes <= 0 || minutes > 240)
        {
            return 0;
        }

        return (int)Math.Round(minutes * 60);
    }

    private void ApplyDurations()
    {
        int work = ReadSeconds(WorkMinutesTextBox.Text);
        int rest = ReadSeconds(BreakMinutesTextBox.Text);
        if (work == 0 || rest == 0)
        {
            // Polska kultura: przecinek to separator dziesiętny, kropka go nie zastąpi.
            _message = "Błędna wartość — wpisz liczbę, np. 25,5";
            UpdateDisplay();
            return;
        }

        _message = null;

        if (!_isRunning)
        {
            _workSeconds = work;
            _breakSeconds = rest;
            _remainingSeconds = _isWorkPhase ? _workSeconds : _breakSeconds;
        }

        UpdateDisplay();
    }

    private void ToggleStartPause()
    {
        ApplyDurations();
        if (_message is not null) return;

        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
        }
        else
        {
            if (_remainingSeconds <= 0)
            {
                _remainingSeconds = _isWorkPhase ? _workSeconds : _breakSeconds;
            }

            _timer.Start();
            _isRunning = true;
        }

        UpdateDisplay();
    }

    private void ResetTimer()
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _message = null;
        ApplyDurations();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;
        if (_remainingSeconds > 0)
        {
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _cycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            _remainingSeconds = _breakSeconds; // przerwa rusza sama, timer nie staje
            _message = null;
        }
        else
        {
            _isWorkPhase = true;
            _remainingSeconds = _workSeconds;
            _timer.Stop();
            _isRunning = false;
            _message = "Koniec przerwy — gotowy do pracy";
        }

        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        TimeTextBlock.Text = $"{_remainingSeconds / 60:00}:{_remainingSeconds % 60:00}";
        PhaseTextBlock.Text = _message ?? (_isWorkPhase ? "Praca" : "Przerwa");
        StartPauseButton.Content = _isRunning ? "Pauza" : "Start";
        CyclesTextBlock.Text = $"Ukończone cykle: {_cycles}";
    }
}
