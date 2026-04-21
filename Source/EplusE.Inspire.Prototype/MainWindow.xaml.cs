using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using EplusE.Inspire.Controls;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.Prototype
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            /*
            editor.Columns.Add(new ColumnDescriptor("Bezeichnung", "Bezeichnung"));


            for (int i = 0; i < 5; i++)
                editor.AvailableItems.Add(new Anweisungstyp {Bezeichnung = "AWT"+i});


            var c = editor.Columns.Count;*/

            DataContext = new MainViewModel();
        }
    }
}
