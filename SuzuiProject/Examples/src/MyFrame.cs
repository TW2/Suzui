using CSDL.Video;

namespace Examples
{
    public class MyFrame : Suzui.Frame
    {
        private readonly Suzui.Button button;

        public MyFrame(string windowName, int width, int height) 
                : base(windowName, width, height)
        {
            button = new Suzui.Button();
            AddComponent(button);
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);
            
             
        }
    }
}