using CSDL.Video;

namespace Suzui
{
    public class Component : Suzui.PaintInterface
    {
        public float X { get; set;}
        public float Y { get; set;}
        public float Width { get; set;}
        public float Height { get; set;}
        public Suzui.Theme.Theme Theme { get; set;}
        public bool OnMouseOver { get; set;}

        public Component(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Theme = new Suzui.Theme.Light();

            OnMouseOver = false;
        }

        public override void Paint(Renderer renderer)
        {
            // On dessine l'arrière-plan
            renderer.DrawColor = Theme.PanelBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));
        }

        public void MouseOver(float mouseX, float mouseY)
        {
            FRect rect = new FRect(X, Y, Width, Height);
            OnMouseOver = rect.Contains(new FPoint(mouseX, mouseY));
        }
    }
}