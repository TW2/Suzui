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

            //========================================================================
            //== LABEL -------------------------------------------------------------==
            //========================================================================
            LabelBackground = Colors.White;
            LabelForeground = Colors.Black;
            LabelBorder = Colors.LightGray;

            //========================================================================
            //== TEXTFIELD ---------------------------------------------------------==
            //========================================================================
            TextFieldBackground = Colors.White;
            TextFieldSelectionBackground = Colors.CornFlowerBlue;
            TextFieldForeground = Colors.Black;
            TextFieldSelectionForeground = Colors.White;
            TextFieldBorder = Colors.LightGray;
            TextFieldBorderOnOver = Colors.Black;
            TextFieldCaret = Colors.Black;
        }
    }
}