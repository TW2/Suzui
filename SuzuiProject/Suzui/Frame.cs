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

        public static string? LastChar { get; set; }
        public Frame(string windowName, int width, int height)
        {
            repaint = false;
            window = new Window(windowName, width, height);
            renderer = new Renderer(window);
            renderer.ClearColor = Color.White;
            LastChar = "";
            CSDL.Input.Keyboards.StartTextInput(window);
            Events.Keyboard.TextInput += MyTextInputEventArgs;
        }

        public void Show()
        {
            bool running = true;
            repaint = true;
            breaker = false;

            long ns = 0L;
            bool backspaceTriggered = false;

            while (running)
            {
                Events.PollAll();
                if (Events.Common.QuitRequested()) running = false;
                if (Events.Keyboard.IsDown(Scancode.Escape)) running = false;
                if (Events.Keyboard.IsDown(Scancode.Backspace)) backspaceTriggered = true;

                // On définit pour tous les composants l'état inactif
                foreach(Component c in components)
                {
                    c.Active = false;
                }

                foreach(Component c in components)
                {
                    // /!\ IMPORTANT /!\ On appelle toutes les méthodes afin de déclencher leur état respectif /!\
                    bool overChanged = MouseOverChanged(c);
                    bool leftPressed = MouseLeftPressed(c);
                    bool leftReleased = MouseLeftReleased(c);
                    bool middlePressed = MouseMiddlePressed(c);
                    bool middleReleased = MouseMiddleReleased(c);
                    bool rightPressed = MouseRightPressed(c);
                    bool rightReleased = MouseRightReleased(c);

                    // On définit pour le composant présent l'état actif
                    if(leftPressed) c.Active = true;

                    // On définit le focus d'un élément
                    if(c.Active)
                    {
                        foreach(Component component in components)
                        {
                            if(component.GetHashCode() != c.GetHashCode())
                            {
                                c.HasFocus = false;
                            }
                        }

                        c.HasFocus = true;
                    }
                    
                    // On se renseigne sur le temps
                    if(c.GetType() == typeof(TextField))
                    {
                        TextField tf = (TextField)c;

                        if(tf.HasFocus == true)
                        {
                            if (backspaceTriggered && tf.Text.Length > 0)
                            {
                                string s1 = tf.Text;
                                string s2 = s1.Substring(0, s1.Length - 1);
                                tf.Text = s2;
                                backspaceTriggered = false;
                            }
                            else
                            {
                                tf.Text = tf.Text + LastChar;
                            }                            
                            LastChar = "";
                            Repaint(); // Active true pour le redessinement, ceci ne redessine pas maintenant
                        }

                        if(tf.OnMouseOver == true)
                        {
                            if(CSDL.Time.Now - ns >= 500_000_000L)
                            {
                                ns = CSDL.Time.Now;
                                tf.CaretUpdate = true;
                                Repaint(); // Active true pour le redessinement, ceci ne redessine pas maintenant
                                break;
                            }
                        }                        
                    }
                    

                    // Si un état a changé on déclenche une requête de redessinement
                    if(overChanged 
                        || leftPressed || leftReleased
                        || middlePressed || middleReleased
                        || rightPressed || rightReleased
                        || c.Active)
                    {
                        Repaint(); // Active true pour le redessinement, ceci ne redessine pas maintenant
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

        public static void MyTextInputEventArgs(CSDL.TextInputEvent args)
        {
            LastChar = args.Text;
        }

        private static bool MouseOverChanged(Component c)
        {
            bool onMouseOverOld = c.OnMouseOver;
            FPoint point = Mouse.GetState().Position;
            c.MouseOver(point.X, point.Y);
            bool onMouseOverNew = c.OnMouseOver;
            return onMouseOverOld != onMouseOverNew;
        }

        private static bool MouseLeftPressed(Component c)
        {
            bool oldState = c.OnMouseLeftPressed;
            bool newState = Events.Mouse.IsDown(MouseButtonFlags.Left);
            c.OnMouseLeftPressed = newState;
            return oldState != newState;
        }

        private static bool MouseLeftReleased(Component c)
        {
            bool oldState = c.OnMouseLeftReleased;
            bool newState = Events.Mouse.IsUp(MouseButtonFlags.Left);
            c.OnMouseLeftReleased = newState;
            return oldState != newState;
        }

        private static bool MouseMiddlePressed(Component c)
        {
            bool oldState = c.OnMouseMiddlePressed;
            bool newState = Events.Mouse.IsDown(MouseButtonFlags.Middle);
            c.OnMouseMiddlePressed = newState;
            return oldState != newState;
        }

        private static bool MouseMiddleReleased(Component c)
        {
            bool oldState = c.OnMouseMiddleReleased;
            bool newState = Events.Mouse.IsUp(MouseButtonFlags.Middle);
            c.OnMouseMiddleReleased = newState;
            return oldState != newState;
        }

        private static bool MouseRightPressed(Component c)
        {
            bool oldState = c.OnMouseRightPressed;
            bool newState = Events.Mouse.IsDown(MouseButtonFlags.Right);
            c.OnMouseRightPressed = newState;
            return oldState != newState;
        }

        private static bool MouseRightReleased(Component c)
        {
            bool oldState = c.OnMouseRightReleased;
            bool newState = Events.Mouse.IsUp(MouseButtonFlags.Right);
            c.OnMouseRightReleased = newState;
            return oldState != newState;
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