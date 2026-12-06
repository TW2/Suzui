using CSDL.Video;

namespace Examples
{
    public class MyFrame : Suzui.Frame
    {
        private readonly Suzui.Button button;
        private readonly Suzui.TextField textField;

        public MyFrame(string windowName, int width, int height) 
                : base(windowName, width, height)
        {
            button = new Suzui.Button();
            textField = new Suzui.TextField(120, 10);

            AddComponent(button);
            AddComponent(textField);
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);
            
             
        }
    }
}