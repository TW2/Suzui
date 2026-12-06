using CSDL.TTF;
using CSDL.Video;

namespace Suzui
{
    public class Button : Component, IDisposable
    {
        public Font Font {get; set;}

        public Button(string text = "Button", int x = 10, int y = 10, int width = 100, int height = 22)
            : base(x, y, width, height)
        {
            Text = text;
            Font = new Font(@"Font/Gontserrat-Regular.ttf", 12);
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            renderer.DrawColor = OnMouseOver ? Theme.ButtonBackgroundOnOver : Theme.ButtonBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));

            // // On dessine l'avant-plan
            // MeasureText(Font, Text);
            // float x = (Width - TextWidth) / 2f;
            // float y = (Height - TextHeight) / 2f;
            // Surface surface = Font.RenderTextBlended(Text, OnMouseOver ? Theme.ButtonForegroundOnOver : Theme.ButtonForeground);
            // Texture texture = new Texture(renderer, surface);
            // renderer.RenderTexture(texture, new FRect(0, 0, TextWidth, TextHeight), new FRect(x, y, TextWidth, TextHeight));
            
            // On dessine la bordure
            renderer.DrawColor = OnMouseOver ? Theme.ButtonBorderOnOver : Theme.ButtonBorder;
            renderer.RenderRect(new FRect(X, Y, Width, Height));

        }        

        public void Dispose()
        {
            Font.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}