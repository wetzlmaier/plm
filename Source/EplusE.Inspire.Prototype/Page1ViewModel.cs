using System.Collections.ObjectModel;
using EplusE.Inspire.DomainModel.EntityFramework;
using EplusE.Inspire.Mvvm.ViewModel;

namespace EplusE.Inspire.Prototype
{
    public class Page1ViewModel : WorkspaceViewModel
    {
        public Page1ViewModel()
            : base("Page1", 1)
        {
            Available = new ObservableCollection<Anweisungstyp> { new Anweisungstyp { Bezeichnung = "Available" } };
        }

        public string Data
        {
            get
            {
                return "Page1";
            }
        }

        public ObservableCollection<Anweisungstyp> Available { get; set; }
    }

    public class Page2ViewModel : WorkspaceViewModel
    {
        public Page2ViewModel()
            : base("Page2", 2)
        {
            Available = new ObservableCollection<Anweisungstyp> { new Anweisungstyp { Bezeichnung = "Available" } };
        }

        public string Data
        {
            get
            {
                return "Page2";
            }
        }

        public ObservableCollection<Anweisungstyp> Available { get; set; }
    }

    public class Page3ViewModel : WorkspaceViewModel
    {
        public Page3ViewModel()
            : base("Page3", 3)
        {
            Available = new ObservableCollection<Anweisungstyp> { new Anweisungstyp { Bezeichnung = "Available" } };
        }

        public string Data
        {
            get
            {
                return "Page3";
            }
        }

        public ObservableCollection<Anweisungstyp> Available { get; set; }
    }
}
