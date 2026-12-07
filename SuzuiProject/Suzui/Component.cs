using CSDL.TTF;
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
        public string Text { get; set; }
        public float TextWidth { get; private set; }
        public float TextHeight { get; private set; }
        public bool Active { get; set; }
        public bool HasFocus { get; set; }
        public bool OnMouseOver { get; set;}
        public bool OnMouseLeftPressed { get; set; }
        public bool OnMouseLeftReleased { get; set; }
        public bool OnMouseMiddlePressed { get; set; }
        public bool OnMouseMiddleReleased { get; set; }
        public bool OnMouseRightPressed { get; set; }
        public bool OnMouseRightReleased { get; set; }

        public Component(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Theme = new Suzui.Theme.Light();
            Text = "Component";

            Active = false;
            HasFocus = false;
            OnMouseOver = false;
            OnMouseLeftPressed = false;
            OnMouseLeftReleased = false;
            OnMouseMiddlePressed = false;
            OnMouseMiddleReleased = false;
            OnMouseRightPressed = false;
            OnMouseRightReleased = false;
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

        public bool IsMouseOut(float mouseX, float mouseY)
        {
            FRect rect = new FRect(X, Y, Width, Height);
            return !rect.Contains(new FPoint(mouseX, mouseY));
        }

        public void MeasureText(Font font, string text)
        {
            int measuredWidth = 0;
            int measuredHeight = 0;
            
            font.GetStringSize(text, out measuredWidth, out measuredHeight);

            if(measuredWidth != 0) TextWidth = measuredWidth;
            if(measuredHeight != 0) TextHeight = measuredHeight;
        }

    }
}