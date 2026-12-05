using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PetOffice.WpfApp.Views
{
    public partial class AnalysisReport : UserControl
    {
        public static readonly DependencyProperty ReportTitleProperty =
            DependencyProperty.Register(nameof(ReportTitle), typeof(string),
                typeof(AnalysisReport), new PropertyMetadata(string.Empty));

        public static readonly DependencyProperty ResultsProperty =
            DependencyProperty.Register(nameof(Results), typeof(IEnumerable),
                typeof(AnalysisReport), new PropertyMetadata(null));

        public string ReportTitle
        {
            get => (string)GetValue(ReportTitleProperty);
            set => SetValue(ReportTitleProperty, value);
        }

        public IEnumerable? Results
        {
            get => (IEnumerable?)GetValue(ResultsProperty);
            set => SetValue(ResultsProperty, value);
        }

        private ScrollViewer? viewer;
        private bool updatingScrollBar;

        public AnalysisReport()
        {
            InitializeComponent();
            Loaded += AnalysisReport_Loaded;
            Unloaded += AnalysisReport_Unloaded;
        }

        // Connect each report to its own scroll viewer when it enters the visual tree.
        private void AnalysisReport_Loaded(object sender, RoutedEventArgs e)
        {
            DisconnectScrollBar();
            ResultsGrid.ApplyTemplate();
            viewer = FindVisualChild<ScrollViewer>(ResultsGrid);

            if (viewer is null) return;

            viewer.ScrollChanged += Viewer_ScrollChanged;
            OverlayScrollBar.ValueChanged += OverlayScrollBar_ValueChanged;
            UpdateScrollBar();
        }

        private void AnalysisReport_Unloaded(object sender, RoutedEventArgs e) =>
            DisconnectScrollBar();

        // Remove subscriptions so switching tabs cannot accumulate handlers.
        private void DisconnectScrollBar()
        {
            if (viewer is not null)
            {
                viewer.ScrollChanged -= Viewer_ScrollChanged;
            }

            OverlayScrollBar.ValueChanged -= OverlayScrollBar_ValueChanged;
            viewer = null;
        }

        private void Viewer_ScrollChanged(object sender, ScrollChangedEventArgs e) =>
            UpdateScrollBar();

        private void UpdateScrollBar()
        {
            if (viewer is null) return;

            // Avoid feeding programmatic scrollbar updates back into the viewer.
            updatingScrollBar = true;
            try
            {
                OverlayScrollBar.Maximum = viewer.ScrollableHeight;
                OverlayScrollBar.ViewportSize = viewer.ViewportHeight;
                OverlayScrollBar.Value = viewer.VerticalOffset;
                OverlayScrollBar.Visibility = viewer.ScrollableHeight > 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            finally
            {
                updatingScrollBar = false;
            }
        }

        private void OverlayScrollBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!updatingScrollBar && viewer is not null &&
                Math.Abs(viewer.VerticalOffset - e.NewValue) > 0.1)
            {
                viewer.ScrollToVerticalOffset(e.NewValue);
            }
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child is T result) return result;

                T? descendant = FindVisualChild<T>(child);
                if (descendant is not null) return descendant;
            }

            return null;
        }
    }
}
