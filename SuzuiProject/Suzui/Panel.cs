using CSDL.Video;

namespace Suzui
{
    public class Panel : Suzui.Component
    {
        private readonly List<Component> components = new List<Component>();

        public Panel(float x, float y, float width, float height) : base(x, y, width, height)
        {
            
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            renderer.DrawColor = Theme.PanelBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));
            
            foreach(Component c in components)
            {
                c.Paint(renderer);
            }
        }

        public void AddComponent(Component c)
        {
            components.Add(c);
        }
    }
}