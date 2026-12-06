using CSDL.Video;

namespace Suzui.Theme
{
    public class Theme
    {
        //========================================================================
        //== PANEL -------------------------------------------------------------==
        //========================================================================
        public Color PanelBackground { get; set; }
        public Color PanelForeground { get; set; }

        //========================================================================
        //== BUTTON ------------------------------------------------------------==
        //========================================================================
        public Color ButtonBackground { get; set; }
        public Color ButtonForeground { get; set; }
        public Color ButtonBorder { get; set; }
        public Color ButtonBackgroundOnOver { get; set; }
        public Color ButtonForegroundOnOver { get; set; }
        public Color ButtonBorderOnOver { get; set; }
        public Color ButtonBackgroundMouseLeftDown { get; set; }
        public Color ButtonForegroundMouseLeftDown { get; set; }
        public Color ButtonBorderMouseLeftDown { get; set; }

        //========================================================================
        //== LABEL -------------------------------------------------------------==
        //========================================================================
        public Color LabelBackground { get; set; }
        public Color LabelForeground { get; set; }
        public Color LabelBorder { get; set; }

        //========================================================================
        //== TEXTFIELD ---------------------------------------------------------==
        //========================================================================
        public Color TextFieldBackground { get; set; }
        public Color TextFieldSelectionBackground { get; set; }
        public Color TextFieldForeground { get; set; }
        public Color TextFieldSelectionForeground { get; set; }
        public Color TextFieldBorder { get; set; }
        public Color TextFieldBorderOnOver { get; set; }
        public Color TextFieldCaret { get; set; }
    }
}