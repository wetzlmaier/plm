using System;
using System.Windows;
using System.Windows.Media;
using EplusE.Inspire.Common.Windows.Media;
using Syncfusion.Windows.Diagram;

namespace EplusE.Inspire.Variantenmanagement.View
{
    public class TableHeader : Node
    {
        private readonly Node _header;

        public TableHeader(DiagramModel model)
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

            _header = new Node
                          {
                              AllowDelete = false,
                              AllowDrop = false,
                              AllowMove = false,
                              AllowPortDrag = false,
                              AllowResize = false,
                              AllowRotate = false,
                              AllowSelect = false,
                              AllowVirtualization = false,
                          };

            model.Nodes.Add(this);
            model.Nodes.Add(_header);
            //AddChild(_header);
        }

        public string Caption
        {
            get { return _header.Label; }
            set
            {
                if (_header.Label == value)
                    return;

                _header.Label = value;
            }
        }

        public void LayoutPosition()
        {
            _header.OffsetX = OffsetX + Padding.Left;
            _header.OffsetY = OffsetY + Padding.Top;
        }

        public void LayoutExtent()
        {
            _header.LabelAngle = LabelAngle;

            var f = TextFormatter.CreateFormattedText(Caption, _header);

            switch ((int) LabelAngle)
            {
                case 0:
                case 180:
                    Width = f.Width + Padding.Left + Padding.Right;
                    Height = f.Height + Padding.Top + Padding.Bottom;
                    break;

                case 90:
                case 270:
                    Width = f.Height + Padding.Left + Padding.Right;
                    Height = f.Width + Padding.Top + Padding.Bottom;
                    break;
                default:
                    throw new InvalidOperationException();
            }

            _header.Width = Width - Padding.Left - Padding.Right;
            _header.Height = Height - Padding.Top - Padding.Bottom;
        }

        public void LayoutContent()
        {
            _header.LabelHorizontalAlignment = LabelHorizontalAlignment;
            _header.LabelVerticalAlignment = LabelVerticalAlignment;

            _header.OffsetX = OffsetX + Padding.Left;
            _header.OffsetY = OffsetY + Padding.Top;
            _header.Width = Width - Padding.Left - Padding.Right;
            _header.Height = Height - Padding.Top - Padding.Bottom;

            _header.LabelFontSize = FontSize;
            _header.LabelFontFamily = FontFamily;
            _header.LabelFontStyle = FontStyle;
            _header.LabelFontWeight = FontWeight;
        }
    }
}
