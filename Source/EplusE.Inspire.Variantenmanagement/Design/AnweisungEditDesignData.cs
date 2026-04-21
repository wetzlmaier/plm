using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using EplusE.Inspire.Common.Windows;
using EplusE.Inspire.Variantenmanagement.ViewModel;

namespace EplusE.Inspire.Variantenmanagement.Design
{
    internal class AnweisungEditDesignData : AnweisungEditViewModel, IAnweisungEditViewModel
    {
        public AnweisungEditDesignData() :base(null, null, null, null)
        {
            Styles = new ObservableCollection<StyleInfo>();

            var style = new Style();
            style.Setters.Add(new Setter(TextElement.FontFamilyProperty, new FontFamily("Tahoma")));
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Normal));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 12.0));
            Styles.Add(new StyleInfo("Normal", typeof(TextElement), style));
            SelectedStyle = Styles[0];

            style = new Style();
            style.Setters.Add(new Setter(TextElement.FontFamilyProperty, new FontFamily("Tahoma")));
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 20.0));
            Styles.Add(new StyleInfo("Überschrift", typeof(TextElement), style));

            style = new Style();
            style.Setters.Add(new Setter(TextElement.FontFamilyProperty, new FontFamily("Tahoma")));
            style.Setters.Add(new Setter(TextElement.FontStyleProperty, FontStyles.Italic));
            style.Setters.Add(new Setter(TextElement.FontWeightProperty, FontWeights.Bold));
            style.Setters.Add(new Setter(TextElement.ForegroundProperty, Brushes.Red));
            style.Setters.Add(new Setter(TextElement.FontSizeProperty, 16.0));
            Styles.Add(new StyleInfo("Warnung", typeof(TextElement), style));

            Document = new FlowDocument(new Paragraph(new Run("Beispieltext")) { Style = Styles[0].Style });
        }
    }
}
