using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using EplusE.Inspire.Common.Windows.Media;
using Syncfusion.Windows.Diagram;

namespace EplusE.Inspire.Variantenmanagement.View
{
    public class TableCell : Node
    {
        private readonly DiagramModel _model;
        private readonly Dictionary<Node, int> _nodes;

        public TableCell(DiagramModel model)
        {
            AllowDelete = false;
            AllowDrop = false;
            AllowMove = false;
            AllowPortDrag = false;
            AllowResize = false;
            AllowRotate = false;
            AllowSelect = false;
            AllowVirtualization = false;
            BorderThickness = new Thickness(1);
            BorderBrush = Brushes.Black;
            Width = 10;
            Height = 10;
            NewZIndex = 0;
            LabelFontSize = FontSize;
            LabelFontFamily = FontFamily;
            LabelFontStyle = FontStyle;
            LabelFontWeight = FontWeight;

            _model = model;
            _nodes = new Dictionary<Node, int>();

            model.Nodes.Add(this);
        }

        public void AddNode(string caption, int position)
        {
            var node = new Node
            {
                AllowDelete = false,
                AllowDrop = false,
                AllowMove = false,
                AllowPortDrag = false,
                AllowResize = false,
                AllowRotate = false,
                AllowSelect = false,
                AllowVirtualization = false,
                Label = caption,
                LabelFontSize = FontSize,
                LabelFontFamily = FontFamily,
                LabelFontStyle = FontStyle,
                LabelFontWeight = FontWeight,
                BorderBrush = Brushes.Black,
                Width = 10,
                Height = 10,
                Shape = Shapes.RoundedRectangle,
                LabelHorizontalAlignment = LabelHorizontalAlignment,
                LabelVerticalAlignment = LabelVerticalAlignment
            };

            _nodes.Add(node, position);
            _model.Nodes.Add(node);
        }

        public void LayoutExtent()
        {
            foreach (Node node in _nodes.Keys)
            {
                var f = TextFormatter.CreateFormattedText(node.Label, node);
                node.Width = f.Width + Padding.Left + Padding.Right;
                node.Height = f.Height + Padding.Top + Padding.Bottom;
            }

            if (_nodes.Count > 0)
            {
                Height = _nodes.Keys.Sum(node => node.Height) + Padding.Top + Padding.Bottom;
                Width = _nodes.Keys.Max(node => node.Width) + Padding.Left + Padding.Right;
            }
        }

        public void LayoutPosition()
        {
            double offsetY = OffsetY + Padding.Top;
            foreach (Node node in _nodes.Keys)
            {
                node.OffsetX = OffsetX + Padding.Left;
                node.OffsetY = offsetY;
                offsetY += node.Height;
            }
        }
    }
}
