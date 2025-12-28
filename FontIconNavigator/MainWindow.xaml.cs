using FontIconNavigator.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace FontIconNavigator
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private int start = 0;
        private int end = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is null || sender is not TextBox) return;

            if (sender == tbStart)
            {
                if(TryParse(tbStart, out start))
                    UpdateView();
            }
            else if (sender == tbEnd)
            {
                if (TryParse(tbEnd, out end))
                    UpdateView();
            }
        }

        private void UpdateView()
        {
            if (end <= start)
                return;
            IconView.Children.Clear();
            IconView.ColumnDefinitions.Clear();
            IconView.RowDefinitions.Clear();
            int numGlyphs = end - start + 1;
            int numCols = Math.Min(numGlyphs, 10);
            if (numCols == 10)
            {
                SortedList<int, int> colsList = new SortedList<int, int>();
                for (int i = 20; i >= 4; i--)
                {
                    int rem = numGlyphs % i;
                    if (rem <= 3)
                    {
                        if (colsList.ContainsKey(rem))
                            continue;

                        colsList.Add(rem, i);
                    }
                }
                numCols = colsList[colsList.Keys.First()];

            }
            int numRows = numGlyphs / numCols + (numGlyphs % numCols > 0 ? 1 : 0);
            for (int i = 0; i < numCols; i++)
                IconView.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            for (int i = 0;i < numRows; i++)
                IconView.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
            int iconCount = start;
            int pos = 0;
            while (iconCount <= end)
            {
                GlyphDescriptor glyphDescriptor = new GlyphDescriptor();
                glyphDescriptor.SetGlyph(iconCount);
                Grid.SetRow(glyphDescriptor, pos / numCols);
                Grid.SetColumn(glyphDescriptor, pos % numCols);
                IconView.Children.Add(glyphDescriptor);
                iconCount++;
                pos++;
            }
        }

        private bool TryParse(TextBox tb, out int number)
        {
            bool bResult = true;
            if (tb.Text.StartsWith("0x"))
            {
                string hex = tb.Text[2..];
                try
                {
                    number = int.Parse(hex, NumberStyles.HexNumber);
                }
                catch (Exception) 
                {
                    number = 0;
                    bResult = false; 
                }
            }
            else
            {
                try
                {
                    number = int.Parse(tb.Text, NumberStyles.Number);
                }
                catch (Exception)
                {
                    number = 0;
                    bResult = false;
                }
            }

            if (end <= start)
            {
                end = start + 0x100;
            }

            if (end - start > 0x400)
            {
                if (tb == tbEnd)
                    start = end - 0x400;
                else if (tb == tbStart)
                    end = start + 0x400;
            }

            tbStart.Text = $"0x{start.ToString("X4")}";
            tbEnd.Text = $"0x{end.ToString("X4")}";

            return bResult;
        }
    }
}
