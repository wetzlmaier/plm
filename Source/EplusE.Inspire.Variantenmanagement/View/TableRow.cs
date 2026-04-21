using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Syncfusion.Windows.Diagram;

namespace EplusE.Inspire.Variantenmanagement.View
{
    public class TableRow
    {
        private double _height;
        private readonly List<TableCell> _cells;
        private readonly DiagramModel _model;
        private TableHeader _header;

        public TableRow(DiagramModel model, string caption)
        {
            _model = model;
            _cells = new List<TableCell>();

            _header = new TableHeader(_model)
            {
                Caption = caption,
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Black,
                Padding = new Thickness(5),
                LabelAngle = 270
            };

            _model.Nodes.Add(_header);
        }

        public TableHeader Header
        {
            get { return _header; }
        }

        public void AddCell(TableCell cell)
        {
            _cells.Add(cell);
            _model.Nodes.Add(cell);
        }

        public IList<TableCell> Cells 
        { 
            get { return _cells.AsReadOnly(); }
        }

        public void DoLayout()
        {
            DoLayout(_height);
        }

        private void DoLayout(double height)
        {

        }

        public double Height
        {
            get
            {
                return _height;
            }
            set
            {
                if (Math.Abs(_height - value) < 0.00001)
                    return;

                _height = value;
                DoLayout(_height);
            }
        }

        public double Width
        {
            get
            {
                return Header.Width + Cells.Sum(cell => cell.Width);
            }
        }
    }
}
