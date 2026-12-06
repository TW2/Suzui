namespace Suzui.Theme
{
    public class Light : Theme
    {
        public Light()
        {
            //========================================================================
            //== PANEL -------------------------------------------------------------==
            //========================================================================
            PanelBackground = Colors.White;
            PanelForeground = Colors.Black;

            //========================================================================
            //== BUTTON ------------------------------------------------------------==
            //========================================================================
            ButtonBackground = Colors.White;
            ButtonForeground = Colors.Gray;
            ButtonBorder = Colors.LightGray;
            ButtonBackgroundOnOver = Colors.WhiteSmoke;
            ButtonForegroundOnOver = Colors.Black;
            ButtonBorderOnOver = Colors.Gray;
            ButtonBackgroundMouseLeftDown = Colors.WhiteSmoke;
            ButtonForegroundMouseLeftDown = Colors.CornFlowerBlue;
            ButtonBorderMouseLeftDown = Colors.CornFlowerBlue;
        }
    }
}