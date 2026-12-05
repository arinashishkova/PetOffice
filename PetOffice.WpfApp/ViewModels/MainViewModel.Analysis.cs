using System.Collections.ObjectModel;
using System.Diagnostics;
using PetOffice.Core.Analysis;
using PetOffice.Core.Models;

namespace PetOffice.WpfApp.ViewModels
{
    public partial class MainViewModel
    {
        // Analysis state
        private string selectedWorkload = "Medium";
        private CancellationTokenSource? analysisCancellationTokenSource;
        private bool isAnalysisRunning;

        private string sequentialTotalTimeText = "Sequential total: -";
        private string parallelTotalTimeText = "Parallel total: -";
        private string resultsComparisonText = "Results comparison: -";
        private string analysisWarningText = "";

        // Pets selected for CPU analysis
        public ObservableCollection<AnalysisPetItem> AnalysisPets { get; } = new();

        public ObservableCollection<string> WorkloadOptions { get; } = new()
        {
            "Small", "Medium", "Large"
        };

        // Separate reports make the two modes easy to compare
        public ObservableCollection<PetAnalysisResult> SequentialResults { get; } = new();
        public ObservableCollection<PetAnalysisResult> ParallelResults { get; } = new();

        public AsyncCommand RunAnalysisCommand { get; private set; } = null!;
        public RelayCommand CancelAnalysisCommand { get; private set; } = null!;
        public RelayCommand<string> SelectWorkloadCommand { get; private set; } = null!;

        public string SelectedWorkload
        {
            get => selectedWorkload;
            set => SetProperty(ref selectedWorkload, value);
        }

        public bool IsAnalysisRunning
        {
            get => isAnalysisRunning;
            private set
            {
                if (!SetProperty(ref isAnalysisRunning, value)) return;

                RunAnalysisCommand.RaiseCanExecuteChanged();
                CancelAnalysisCommand.RaiseCanExecuteChanged();
                SelectWorkloadCommand.RaiseCanExecuteChanged();
            }
        }

        public string SequentialTotalTimeText
        {
            get => sequentialTotalTimeText;
            private set => SetProperty(ref sequentialTotalTimeText, value);
        }

        public string ParallelTotalTimeText
        {
            get => parallelTotalTimeText;
            private set => SetProperty(ref parallelTotalTimeText, value);
        }

        public string ResultsComparisonText
        {
            get => resultsComparisonText;
            private set => SetProperty(ref resultsComparisonText, value);
        }

        public string AnalysisWarningText
        {
            get => analysisWarningText;
            private set => SetProperty(ref analysisWarningText, value);
        }

        // Creates the commands used by the analysis section.
        private void InitializeAnalysis()
        {
            RunAnalysisCommand = new AsyncCommand(
                RunAnalysisAsync,
                () => !IsAnalysisRunning);

            CancelAnalysisCommand = new RelayCommand(
                CancelAnalysis,
                () => IsAnalysisRunning);

            SelectWorkloadCommand = new RelayCommand<string>(
                workload =>
                {
                    if (!string.IsNullOrWhiteSpace(workload))
                    {
                        SelectedWorkload = workload;
                    }
                },
                workload => !IsAnalysisRunning && !string.IsNullOrWhiteSpace(workload));
        }

        // Keeps the analysis selection list in sync with repository pets
        private void RefreshAnalysisPets()
        {
            AnalysisPets.Clear();

            foreach (OfficePet pet in GetAllPets())
            {
                AnalysisPets.Add(new AnalysisPetItem(pet));
            }
        }

        // Uses one snapshot list for both modes so the input is identical
        private async Task RunAnalysisAsync()
        {
            List<AnalysisPetItem> selectedItems = AnalysisPets
                .Where(item => item.IsSelected)
                .ToList();

            // Show the warning directly in the CPU panel
            if (selectedItems.Count < 3)
            {
                AnalysisWarningText = "Please select at least 3 pets before starting the analysis.";
                ResultsComparisonText = "Results comparison: -";
                Log.Insert(0, "Select at least three pets for analysis.");
                return;
            }

            AnalysisWarningText = "";

            // Snapshot keeps the input unchanged during calculation
            List<PetAnalysisSnapshot> snapshots = selectedItems
                .Select(item => new PetAnalysisSnapshot(
                    item.Pet.Name,
                    item.Pet.GetType().Name,
                    item.Pet.Energy,
                    item.Pet.TasksCompleted,
                    item.Pet.ReactionsCount))
                .ToList();

            int workload = GetWorkloadIterations();

            analysisCancellationTokenSource?.Dispose();
            analysisCancellationTokenSource = new CancellationTokenSource();
            CancellationToken token = analysisCancellationTokenSource.Token;

            IsAnalysisRunning = true;
            SequentialResults.Clear();
            ParallelResults.Clear();

            SequentialTotalTimeText = "Sequential total: running...";
            ParallelTotalTimeText = "Parallel total: waiting...";
            ResultsComparisonText = "Results comparison: waiting...";

            try
            {
                PetPerformanceAnalyzer analyzer = new();

                // Sequential analysis.
                List<PetAnalysisResult> sequentialResults =
                    await RunSequentialAsync(
                        snapshots, workload, token, analyzer);

                foreach (PetAnalysisResult result in sequentialResults)
                {
                    SequentialResults.Add(result);
                }

                // Do not start parallel analysis after cancellation.
                if (token.IsCancellationRequested)
                {
                    foreach (PetAnalysisSnapshot snapshot in snapshots)
                    {
                        ParallelResults.Add(CreateNotStartedResult(snapshot));
                    }

                    ParallelTotalTimeText = "Parallel total: not started";
                    ResultsComparisonText = "Results comparison: cancelled";
                    return;
                }

                // Parallel analysis.
                List<PetAnalysisResult> parallelResults =
                    await RunParallelAsync(
                        snapshots, workload, token, analyzer);

                foreach (PetAnalysisResult result in parallelResults)
                {
                    ParallelResults.Add(result);
                }

                // Incomplete calculations must not be compared.
                if (token.IsCancellationRequested)
                {
                    ResultsComparisonText = "Results comparison: cancelled";
                    return;
                }

                ResultsComparisonText =
                    ResultsMatch(sequentialResults, parallelResults)
                        ? "Results comparison: match"
                        : "Results comparison: different";
            }
            finally
            {
                IsAnalysisRunning = false;
                analysisCancellationTokenSource?.Dispose();
                analysisCancellationTokenSource = null;
            }
        }

        // Process pets one by one while preserving partial results.
        private async Task<List<PetAnalysisResult>> RunSequentialAsync(
            IReadOnlyList<PetAnalysisSnapshot> snapshots,
            int workload,
            CancellationToken token,
            PetPerformanceAnalyzer analyzer)
        {
            List<PetAnalysisResult> results = new();
            Stopwatch stopwatch = Stopwatch.StartNew();

            foreach (PetAnalysisSnapshot snapshot in snapshots)
            {
                PetAnalysisResult result;

                if (token.IsCancellationRequested)
                {
                    result = CreateNotStartedResult(snapshot);
                }
                else
                {
                    result = await AnalyzeSnapshotAsync(
                        snapshot, workload, token, analyzer);
                }

                results.Add(result);
            }

            stopwatch.Stop();

            SequentialTotalTimeText = token.IsCancellationRequested
                ? $"Sequential total: cancelled ({stopwatch.Elapsed.TotalSeconds:F2} s)"
                : $"Sequential total: {stopwatch.Elapsed.TotalSeconds:F2} s";

            return results;
        }

        // Run calculations concurrently and preserve every task result.
        private async Task<List<PetAnalysisResult>> RunParallelAsync(
            IReadOnlyList<PetAnalysisSnapshot> snapshots,
            int workload,
            CancellationToken token,
            PetPerformanceAnalyzer analyzer)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            Task<PetAnalysisResult>[] tasks = snapshots
                .Select(snapshot => AnalyzeSnapshotAsync(
                    snapshot, workload, token, analyzer))
                .ToArray();

            PetAnalysisResult[] results = await Task.WhenAll(tasks);

            stopwatch.Stop();

            ParallelTotalTimeText = token.IsCancellationRequested
                ? $"Parallel total: cancelled ({stopwatch.Elapsed.TotalSeconds:F2} s)"
                : $"Parallel total: {stopwatch.Elapsed.TotalSeconds:F2} s";

            return results.ToList();
        }

        // Return a result even when cancellation occurs before execution.
        private static Task<PetAnalysisResult> AnalyzeSnapshotAsync(
            PetAnalysisSnapshot snapshot,
            int workload,
            CancellationToken token,
            PetPerformanceAnalyzer analyzer)
        {
            return Task.Run(() =>
            {
                if (token.IsCancellationRequested)
                {
                    return CreateNotStartedResult(snapshot);
                }

                return analyzer.Analyze(snapshot, workload, token);
            });
        }

        // Represent calculations that never started.
        private static PetAnalysisResult CreateNotStartedResult(
            PetAnalysisSnapshot snapshot)
        {
            return new PetAnalysisResult(
                snapshot.Name,
                snapshot.Type,
                PetAnalysisStatus.Cancelled,
                "Not started.",
                TimeSpan.Zero);
        }

        // Durations may differ, but statuses and calculated results should match
        private static bool ResultsMatch(
            IReadOnlyList<PetAnalysisResult> sequentialResults,
            IReadOnlyList<PetAnalysisResult> parallelResults)
        {
            if (sequentialResults.Count != parallelResults.Count) return false;

            for (int i = 0; i < sequentialResults.Count; i++)
            {
                PetAnalysisResult sequential = sequentialResults[i];
                PetAnalysisResult parallel = parallelResults[i];

                if (sequential.PetName != parallel.PetName
                    || sequential.PetType != parallel.PetType
                    || sequential.Status != parallel.Status
                    || sequential.ResultText != parallel.ResultText)
                {
                    return false;
                }
            }

            return true;
        }

        private void CancelAnalysis()
        {
            analysisCancellationTokenSource?.Cancel();
        }

        private int GetWorkloadIterations() => SelectedWorkload switch
        {
            "Small" => 1_000_000,
            "Large" => 15_000_000,
            _ => 5_000_000
        };
    }
}
