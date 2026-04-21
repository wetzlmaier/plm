using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Syncfusion.Windows.Diagram;

namespace EplusE.Inspire.Variantenmanagement.View
{
    public class Table
    {
        private readonly DiagramControl _control;
        private readonly List<TableHeader> _rowHeaders;
        private readonly List<TableHeader> _columnHeaders;
        private readonly TableCell[][] _cells;

        public Table(string[] rowHeaders, string[] columnHeaders, DiagramControl control)
        {
            Padding = new Thickness(10);

            _control = control;
            _columnHeaders = new List<TableHeader>();
            _rowHeaders = new List<TableHeader>();

            _cells = new TableCell[rowHeaders.Length][];

            foreach (var rowHeader in rowHeaders.Select(t => new TableHeader(_control.Model)
                                                                 {
                                                                     Caption = t,
                                                                     LabelAngle = 270,
                                                                     Padding = new Thickness(5),
                                                                     FontSize = control.FontSize,
                                                                     FontFamily = control.FontFamily,
                                                                     FontStyle = control.FontStyle,
                                                                     FontWeight = control.FontWeight,
                                                                 }))
            {
                _rowHeaders.Add(rowHeader);
            }

            foreach (var columnHeader in columnHeaders.Select(t => new TableHeader(_control.Model)
                                                                       {
                                                                           Caption = t,
                                                                           LabelHorizontalAlignment = HorizontalAlignment.Left,
                                                                           Padding = new Thickness(5),
                                                                           FontSize = control.FontSize,
                                                                           FontFamily = control.FontFamily,
                                                                           FontStyle = control.FontStyle,
                                                                           FontWeight = control.FontWeight,
                                                                       }))
            {
                _columnHeaders.Add(columnHeader);
            }

            for (int row = 0; row < rowHeaders.Length; row++)
            {
                _cells[row] = new TableCell[columnHeaders.Length];

                for (int column = 0; column < columnHeaders.Length; column++)
                {
                    _cells[row][column] = new TableCell(_control.Model)
                    {
                        FontSize = control.FontSize,
                        FontFamily = control.FontFamily,
                        FontStyle = control.FontStyle,
                        FontWeight = control.FontWeight,
                        Padding = new Thickness(5)
                    };
                }
            }
        }

        public TableCell GetCell(int row, int column)
        {
            return _cells[row][column];
        }

        public Thickness Padding { get; set; }

        public void LayoutExtent()
        {
            foreach (TableHeader header in _columnHeaders)
            {
                header.LayoutExtent();
            }

            foreach (TableHeader header in _rowHeaders)
            {
                header.LayoutExtent();
            }

            foreach (TableCell[] row in _cells)
            {
                foreach (TableCell cell in row)
                {
                    cell.LayoutExtent();
                }
            }

            var cellHeights = new List<double>();
            var cellWidths = new List<double>(from c in _cells[0] select 0.0);

            foreach (TableCell[] row in _cells)
            {
                double height = 0;
                for (int c = 0; c < row.Length; c++)
                {
                    TableCell cell = row[c];
                    height = Math.Max(height, cell.Height);
                    cellWidths[c] = Math.Max(cellWidths[c], cell.Width);
                }
                cellHeights.Add(height);
            }

            double offsetX = Padding.Left + _rowHeaders.Max(row => row.Width);
            double offsetY = Padding.Top;
            for (int i = 0; i < _columnHeaders.Count; i++)
            {
                TableHeader header = _columnHeaders[i];
                header.OffsetX = offsetX;
                header.OffsetY = offsetY;
                header.LayoutPosition();
                header.Width = Math.Max(header.Width, cellWidths[i]);
                header.LayoutContent();
                offsetX += header.Width;
            }

            offsetX = Padding.Left;
            offsetY = Padding.Top + _columnHeaders.Max(column => column.Height);
            for (int i = 0; i < _rowHeaders.Count; i++)
            {
                TableHeader header = _rowHeaders[i];
                header.OffsetX = offsetX;
                header.OffsetY = offsetY;
                header.LayoutPosition();
                header.Height = Math.Max(header.Height, cellHeights[i]);
                header.LayoutContent();
                offsetY += header.Height;
            }

            offsetY = Padding.Top + _columnHeaders.Max(c => c.Height);

            for (int i = 0; i < _cells.Length; i++)
            {
                TableCell[] row = _cells[i];
                offsetX = Padding.Left + _rowHeaders.Max(r => r.Width);

                for (int c = 0; c < row.Length; c++)
                {
                    TableCell cell = row[c];
                    cell.OffsetX = offsetX;
                    cell.OffsetY = offsetY;
                    cell.LayoutPosition();
                    cell.Height = _rowHeaders[i].Height;
                    cell.Width = _columnHeaders[c].Width;

                    offsetX += _columnHeaders[c].Width;
                }

                offsetY += _rowHeaders[i].Height;
            }
        }
    }
}
