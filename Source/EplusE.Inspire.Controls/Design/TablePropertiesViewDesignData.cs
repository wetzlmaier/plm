using System.Windows;
using System.Windows.Media;
using EplusE.Inspire.Controls.ViewModel;

namespace EplusE.Inspire.Controls.Design
{
    public class TablePropertiesViewDesignData : TablePropertiesViewModel
    {
        public TablePropertiesViewDesignData()
        {
            AutoWidth = false;
            BorderBrush = Brushes.Red;
            BorderThickness=new Thickness(1.1);
            ColumnCount = 3;
            ColumnWidth = 100;
            RowCount = 3;
        }
    }
}
