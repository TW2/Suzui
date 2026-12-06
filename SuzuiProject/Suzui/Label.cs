using CSDL.TTF;
using CSDL.Video;

namespace Suzui
{
    // TODO Ajouter support HTML
    public class Label : Suzui.Component
    {
        public string FontPath {get; set;}
        public float FontPointSize {get; set;}
        public bool Opaque {get; set;}
        public bool BorderVisible {get; set;}

        public Label(float x, float y, float width, float height) : base(x, y, width, height)
        {
            Text = "Label";
            FontPath = AppDomain.CurrentDomain.BaseDirectory + @"Assets/Fonts/gontserrat/Gontserrat-Regular.ttf";
            FontPointSize = 12f;
            Opaque = false;
            BorderVisible = true;
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            if (Opaque)
            {
                renderer.DrawColor = Theme.LabelBackground;
                renderer.RenderFillRect(new FRect(X, Y, Width, Height));
            }
            
            // On dessine l'avant-plan
            using(Font font = new Font(FontPath, FontPointSize))
            {
                MeasureText(font, Text);
                using(Surface surface = font.RenderTextBlended(Text, Theme.LabelForeground))
                {
                    using (Texture texture = new Texture(renderer, surface))
                    {
                        renderer.RenderTexture(texture, new FRect(0, 0, TextWidth, TextHeight), new FRect(X + 2, Y + 2, TextWidth, TextHeight));
                    }
                }
            }

            // On dessine la bordure
            if (BorderVisible)
            {
                renderer.DrawColor = Theme.LabelBorder;
                renderer.RenderRect(new FRect(X, Y, Width, Height));
            }

        }
    }
}