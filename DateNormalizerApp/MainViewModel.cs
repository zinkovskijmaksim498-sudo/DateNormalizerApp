using System.Windows.Input;

namespace DateNormalizerApp
{
    public sealed class MainViewModel : ObservableObject
    {
        private string _input = string.Join(Environment.NewLine,
            "Operation 5.May amount=1200 UAH",
            "Date: may-5; operator=ivan",
            "Operation Jul 16 amount=75.50 USD",
            "Report 31-Feb",
            "Payment 0-May",
            "Julyfiyfuy16",
            "no date here");

        private IReadOnlyList<DateRecord> _records = Array.Empty<DateRecord>();
        private string _unrecognized = "", _status = "";

        public MainViewModel()
        {
            ProcessCommand = new RelayCommand(Process, () => !string.IsNullOrWhiteSpace(Input));
            Process();
        }

        public string Input { get => _input; set => Set(ref _input, value); }
        public IReadOnlyList<DateRecord> Records { get => _records; private set => Set(ref _records, value); }
        public string Unrecognized { get => _unrecognized; private set => Set(ref _unrecognized, value); }
        public string Status { get => _status; private set => Set(ref _status, value); }
        public ICommand ProcessCommand { get; }

        private void Process()
        {
            Records = Input.Split('\n')
                .Select(line => line.TrimEnd('\r'))
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(DateNormalizer.Process)
                .ToList();
            var failed = Records.Where(r => r.Status != DateNormalizer.Recognized).ToList();
            Unrecognized = string.Join(Environment.NewLine, failed.Select(r => $"{r.Source}  —  {r.Status}"));
            Status = $"Рядків: {Records.Count}, розпізнано: {Records.Count - failed.Count}";
        }
    }
}
