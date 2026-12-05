using CSDL.Video;

namespace Suzui
{
    public class Button : Component
    {
        //private string? text;        

        public Button(string text = "Button", int x = 10, int y = 10, int width = 100, int height = 22)
            : base(x, y, width, height)
        {
            
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            renderer.DrawColor = OnMouseOver ? Theme.ButtonBackgroundOnOver : Theme.ButtonBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));

            // On dessine l'avant-plan
            renderer.DrawColor = OnMouseOver ? Theme.ButtonForegroundOnOver : Theme.ButtonForeground;
            // TODO
            
            // On dessine la bordure
            renderer.DrawColor = OnMouseOver ? Theme.ButtonBorderOnOver : Theme.ButtonBorder;
            renderer.RenderRect(new FRect(X, Y, Width, Height));

        }

        
    }
}