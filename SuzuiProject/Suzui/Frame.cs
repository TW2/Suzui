using CSDL;
using CSDL.Input;
using CSDL.Video;

namespace Suzui
{
    public class Frame : Suzui.PaintInterface, IDisposable
    {

        private readonly Window window;
        private readonly Renderer renderer;
        private bool repaint; // Repaint if true in the loop
        private bool breaker; // Loop breaker
        private readonly List<Component> components = new List<Component>();
        

        public Frame(string windowName, int width, int height)
        {
            repaint = false;
            window = new Window(windowName, width, height);
            renderer = new Renderer(window);
            renderer.ClearColor = Color.White;

        }

        public void Show()
        {
            bool running = true;
            repaint = true;
            breaker = false;
            while (running)
            {
                Events.PollAll();
                if (Events.Common.QuitRequested()) running = false;
                if (Events.Keyboard.IsDown(Scancode.Escape)) running = false;

                foreach(Component c in components)
                {
                    bool onMouseOverOld = c.OnMouseOver;
                    FPoint point = Mouse.GetState().Position;
                    c.MouseOver(point.X, point.Y);
                    bool onMouseOverNew = c.OnMouseOver;
                    if(onMouseOverOld != onMouseOverNew)
                    {
                        Repaint();
                        break;
                    }                    
                }

                if(breaker == true)
                {
                    break;
                }

                if(repaint == true)
                {
                    renderer.Clear();
                    Paint(renderer);
                    foreach(Component c in components)
                    {                                
                        c.Paint(renderer);
                    }
                    renderer.Present();
                    repaint = false;
                }
            }
        }
        

        public override void Paint(Renderer renderer)
        {
            
        }

        public void Repaint()
        {
            repaint = true;
        }

        public void AddComponent(Component component)
        {
            components.Add(component);
        }

        public void Pause(bool doPause)
        {
            if(doPause == true)
            {
                breaker = true;
            }
            else
            {
                Show();
            }
        }

        public void Dispose()
        {
            Free();
            GC.SuppressFinalize(this);
        }

        public void Free()
        {
            renderer.Dispose();
            window.Dispose();
        }
    }
}