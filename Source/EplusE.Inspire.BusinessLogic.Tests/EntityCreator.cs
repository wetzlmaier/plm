using System;
using System.Drawing;
using EplusE.Inspire.Common.Windows.Media.Imaging;
using EplusE.Inspire.DomainModel.EntityFramework;

namespace EplusE.Inspire.BusinessLogic.Tests
{
    public static class EntityCreator
    {
        public static Produktmerkmal CreateProduktmerkmal(IBusinessService service)
        {
            var merkmal = service.Crud<Produktmerkmal>().Create();
            merkmal.Laenge = 10;
            merkmal.Bezeichnung = CreateUniqueString();
            merkmal.Merkmalsgruppe = CreateMerkmalsgruppe(service);
            var auspraegung = CreateAuspraegung(service, merkmal);
            merkmal.Auspraegungen.Add(auspraegung);
            service.Crud<Produktmerkmal>().Save(merkmal);
            return service.Crud<Produktmerkmal>().LoadById(merkmal.Id, new EntityView<Produktmerkmal>(x=>x.Auspraegungen, y=>y.Merkmalsgruppe));
        }

        public static Merkmalsgruppe CreateMerkmalsgruppe(IBusinessService service)
        {
            var gruppe = service.Crud<Merkmalsgruppe>().Create();
            gruppe.Bezeichnung = CreateUniqueString();
            service.Crud<Merkmalsgruppe>().Save(gruppe);
            return service.Crud<Merkmalsgruppe>().LoadById(gruppe.Id);
        }

        public static Produktgruppe CreateProduktgruppe(IBusinessService service)
        {
            var gruppe = service.Crud<Produktgruppe>().Create();
            gruppe.Bezeichnung = CreateUniqueString();
            service.Crud<Produktgruppe>().Save(gruppe);
            return service.Crud<Produktgruppe>().LoadById(gruppe.Id);
        }

        public static Auspraegung CreateAuspraegung(IBusinessService service, Produktmerkmal merkmal)
        {
            var auspraegung = service.Crud<Auspraegung>().Create();
            auspraegung.Bezeichnung = CreateUniqueString();
            auspraegung.Bestellcode = auspraegung.Bezeichnung.Substring(0, merkmal.Laenge);
            auspraegung.ProduktmerkmalId = merkmal.Id;
            /*
            var bestellcode = new char[merkmal.Laenge];
            for (int i = 0; i < bestellcode.Length; i++)
                bestellcode[i] = 'x';
            auspraegung.Bestellcode = new string(bestellcode);*/
            auspraegung.Image = BitmapSourceHelper.LoadBitmap(new Bitmap(10, 10));
            return auspraegung;
        }

        public static string CreateUniqueString()
        {
            return Guid.NewGuid().ToString();
        }

        public static Anweisung CreateAnweisung(IBusinessService service)
        {
            var anweisung = service.Crud<Anweisung>().Create();
            anweisung.AnweisungstypId = CreateAnweisungstyp(service).Id;
            anweisung.Bezeichnung = CreateUniqueString();
            anweisung.ProzessmodulId = CreateProzessmodul(service).Id;
            anweisung.Text = anweisung.Bezeichnung;
            return anweisung;
        }

        private static Prozessmodul CreateProzessmodul(IBusinessService service)
        {
            var prozessmodul = service.Crud<Prozessmodul>().Create();
            prozessmodul.Bezeichnung = CreateUniqueString();
            service.Crud<Prozessmodul>().Save(prozessmodul);
            return service.Crud<Prozessmodul>().LoadById(prozessmodul.Id); 
        }

        public static Anweisungstyp CreateAnweisungstyp(IBusinessService service)
        {
            var anweisungstyp = service.Crud<Anweisungstyp>().Create();
            anweisungstyp.Bezeichnung = CreateUniqueString();
            service.Crud<Anweisungstyp>().Save(anweisungstyp);
            return service.Crud<Anweisungstyp>().LoadById(anweisungstyp.Id);
        }
    }
}
