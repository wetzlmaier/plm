using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using EplusE.Inspire.DomainModel.EntityFramework;
using Syncfusion.Windows.Diagram;

namespace EplusE.Inspire.Variantenmanagement.View
{
    /// <summary>
    /// Interaction logic for ProcessFlow.xaml
    /// </summary>
    public partial class ProcessFlow : UserControl
    {
        public ProcessFlow()
        {
            InitializeComponent();

            //var produkt = new Produkt { Bezeichnung = "NeuesProdukt" };
            //var produktKnoten = new Baumknoten { Produkt = produkt };

            var produktversion = new Produktversion();
            var produktversionKnoten = new Baumknoten { Produktversion = produktversion };

            var assemblingModul = new Prozessmodul { Bezeichnung = "Assembling" };
            var assemblingAnweisung1 = new Anweisung { Bezeichnung = "Zusammenbauen1", Text = "So baut man das zusammen" };
            produktversion.Zuordnungen.Add(new Zuordnung { Produktversion = produktversion, Prozessmodul = assemblingModul, Anweisung = assemblingAnweisung1 });
            var assemblingAnweisung2 = new Anweisung { Bezeichnung = "Zusammenbauen2", Text = "So baut man das zusammen" };
            produktversion.Zuordnungen.Add(new Zuordnung { Produktversion = produktversion, Prozessmodul = assemblingModul, Anweisung = assemblingAnweisung2 });

            var assemblingKnoten = new Baumknoten { Prozessmodul = assemblingModul, ElternKnoten = produktversionKnoten };
            produktversionKnoten.KindKnoten.Add(assemblingKnoten);

            var pruefenModul = new Prozessmodul { Bezeichnung = "Prüfen" };
            var pruefenAnweisung1 = new Anweisung { Bezeichnung = "Prüfen1", Text = "So prüft man das" };
            produktversion.Zuordnungen.Add(new Zuordnung { Reihenfolge = 1, Produktversion = produktversion, Prozessmodul = pruefenModul, Anweisung = pruefenAnweisung1 });
            var pruefenAnweisung2 = new Anweisung { Bezeichnung = "Prüfen2", Text = "So prüft man das" };
            produktversion.Zuordnungen.Add(new Zuordnung { Reihenfolge = 2, Produktversion = produktversion, Prozessmodul = pruefenModul, Anweisung = pruefenAnweisung2 });
            var pruefenKnoten = new Baumknoten { Prozessmodul = pruefenModul, ElternKnoten = produktversionKnoten };
            produktversionKnoten.KindKnoten.Add(pruefenKnoten);

            var baugruppe = new Baugruppe { Bezeichnung = "Baugruppe" };
            var baugruppeVerwendung = new BaugruppeVerwendung { Baugruppe = baugruppe };
            var baugruppeVerwendungKnoten = new Baumknoten { BaugruppeVerwendung = baugruppeVerwendung };

            var bauteil1 = new Bauteil { Bezeichnung = "Bauteil1" };
            var bauteilVerwendung1 = new BauteilVerwendung { Bauteil = bauteil1, Menge = 2, Prozessmodul = assemblingModul };
            var bauteilVerwendung1Knoten = new Baumknoten { BauteilVerwendung = bauteilVerwendung1, ElternKnoten = baugruppeVerwendungKnoten };
            baugruppeVerwendungKnoten.KindKnoten.Add(bauteilVerwendung1Knoten);

            var bauteil2 = new Bauteil { Bezeichnung = "Bauteil2" };
            var bauteilVerwendung2 = new BauteilVerwendung { Bauteil = bauteil2, Menge = 3, Prozessmodul = assemblingModul };
            var bauteilVerwendung2Knoten = new Baumknoten { BauteilVerwendung = bauteilVerwendung2, ElternKnoten = baugruppeVerwendungKnoten };
            baugruppeVerwendungKnoten.KindKnoten.Add(bauteilVerwendung2Knoten);

            produktversionKnoten.KindKnoten.Add(baugruppeVerwendungKnoten);

            BuildModel(produktversion);
        }

        void BuildModel(Produktversion produktversion)
        {
            var prozessmodule = (from z in produktversion.Zuordnungen select z.Prozessmodul).Distinct();
            var prozessmoduleBezeichnungen = new List<string>(from p in prozessmodule select p.Bezeichnung);

            _table = new Table(new[] { "Anweisungen", "Material", "Maschinen/Werkzeuge" }, prozessmoduleBezeichnungen.ToArray(), diagramControl);

            var group = (from z in produktversion.Zuordnungen 
                                 group z by new {z.Prozessmodul, z.Anweisung} into g
                                 select g);

            int position = 0;
            foreach (var g in group)
            {
                var column=prozessmoduleBezeichnungen.IndexOf(g.Key.Prozessmodul.Bezeichnung);

                var cell=_table.GetCell(0, column);
                cell.AddNode(g.Key.Anweisung.Bezeichnung, position++);
            }
        }

        private readonly IDictionary<Prozessmodul, TableHeader> _prozessmodulIndex = new Dictionary<Prozessmodul, TableHeader>();
        private Table _table;

        private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            _table.LayoutExtent();
        }
    }
}
