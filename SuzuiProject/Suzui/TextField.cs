using CSDL.TTF;
using CSDL.Video;

namespace Suzui
{
    public class TextField : Suzui.Component
    {
        public string FontPath {get; set;}
        public float FontPointSize {get; set;}

        public TextField(float x, float y, float width = 150, float height = 22) : base(x, y, width, height)
        {
            Text = "TextField";
            FontPath = AppDomain.CurrentDomain.BaseDirectory + @"Assets/Fonts/gontserrat/Gontserrat-Regular.ttf";
            FontPointSize = 12f;
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            renderer.DrawColor = Theme.TextFieldBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));

            // On dessine l'avant-plan
            using(Font font = new Font(FontPath, FontPointSize))
            {
                MeasureText(font, Text);
                float y = (Height - TextHeight) / 2f;
                using(Surface surface = font.RenderTextBlended(Text, Theme.TextFieldForeground))
                {
                    using (Texture texture = new Texture(renderer, surface))
                    {
                        renderer.RenderTexture(texture, new FRect(0, 0, TextWidth, TextHeight), new FRect(X + 4, Y + y, TextWidth, TextHeight));
                    }
                }
            }
               
            
            // On dessine la bordure
            renderer.DrawColor = OnMouseOver ? Theme.TextFieldBorderOnOver : Theme.TextFieldBorder;
            renderer.RenderRect(new FRect(X, Y, Width, Height));
        }
    }
}