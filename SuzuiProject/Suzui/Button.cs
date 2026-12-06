using CSDL.TTF;
using CSDL.Video;

using Suzui.Theme;

namespace Suzui
{
    public class Button : Component
    {

        public string FontPath {get; set;}
        public float FontPointSize {get; set;}

        public Button(string text = "Button", float x = 10, float y = 10, float width = 100, float height = 22)
            : base(x, y, width, height)
        {
            Text = text;
            FontPath = AppDomain.CurrentDomain.BaseDirectory + @"Assets/Fonts/gontserrat/Gontserrat-Regular.ttf";
            FontPointSize = 12f;
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            renderer.DrawColor = OnMouseOver ? Theme.ButtonBackgroundOnOver : Theme.ButtonBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));

            // On dessine l'avant-plan
            using(Font font = new Font(FontPath, FontPointSize))
            {
                MeasureText(font, Text);
                float x = (Width - TextWidth) / 2f;
                float y = (Height - TextHeight) / 2f;
                using(Surface surface = font.RenderTextBlended(Text, OnMouseOver ? (OnMouseLeftPressed ? Theme.ButtonForegroundMouseLeftDown : Theme.ButtonForegroundOnOver) : Theme.ButtonForeground))
                {
                    using (Texture texture = new Texture(renderer, surface))
                    {
                        renderer.RenderTexture(texture, new FRect(0, 0, TextWidth, TextHeight), new FRect(X + x, Y + y, TextWidth, TextHeight));
                    }
                }
            }
               
            
            // On dessine la bordure
            renderer.DrawColor = OnMouseOver ? (OnMouseLeftPressed ? Theme.ButtonBorderMouseLeftDown : Theme.ButtonBorderOnOver) : Theme.ButtonBorder;
            renderer.RenderRect(new FRect(X, Y, Width, Height));
        }
    }
}