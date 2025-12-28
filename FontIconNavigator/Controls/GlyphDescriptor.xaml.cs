using Microsoft.UI.Xaml.Controls;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace FontIconNavigator.Controls
{
    public sealed partial class GlyphDescriptor : UserControl
    {
        public GlyphDescriptor()
        {
            InitializeComponent();
        }

        public void SetGlyph(int codepoint)
        {
            string? glyph = null;
            try
            {
                glyph = char.ConvertFromUtf32(codepoint);
            }
            catch (Exception) { }
            string hex = codepoint.ToString("X4");
            if (glyph is not null)
                fi.Glyph = glyph;
            tx.Text = $"U+{hex}";
        }
    }
}
