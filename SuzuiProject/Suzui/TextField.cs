using CSDL.TTF;
using CSDL.Video;

namespace Suzui
{
    public class TextField : Suzui.Component
    {
        public string FontPath { get; set; }
        public float FontPointSize { get; set; }
        public bool CaretUpdate { get; set; }
        public bool CaretVisible { get; set; }

        public TextField(float x, float y, float width = 150, float height = 22) : base(x, y, width, height)
        {
            Text = "";
            FontPath = AppDomain.CurrentDomain.BaseDirectory + @"Assets/Fonts/gontserrat/Gontserrat-Regular.ttf";
            FontPointSize = 12f;
            CaretUpdate = true;
            CaretVisible = true;
        }

        public override void Paint(Renderer renderer)
        {
            base.Paint(renderer);

            // On dessine l'arrière-plan
            renderer.DrawColor = Theme.TextFieldBackground;
            renderer.RenderFillRect(new FRect(X, Y, Width, Height));

            // On dessine l'avant-plan
            using(Font font = new Font(FontPath, FontPointSize))
            {
                if(Text.Length > 0)
                {
                    MeasureText(font, Text);
                    float y = (Height - TextHeight) / 2f;
                    float w = TextWidth > Width - 8 ? Width - 8 : TextWidth;
                    using(Surface surface = font.RenderTextBlended(Text, Theme.TextFieldForeground))
                    {
                        using (Texture texture = new Texture(renderer, surface))
                        {
                            renderer.RenderTexture(texture, new FRect(0, 0, w, TextHeight), new FRect(X + 4, Y + y, w, TextHeight));
                        }
                    }

                    // On dessine la barre après le texte qui clignotte si CaretUpdate est true
                    if(CaretUpdate == true)
                    {
                        if (CaretVisible)
                        {
                            renderer.DrawColor = Theme.TextFieldForeground;
                            renderer.RenderLine(new Line(X + 4 + w + 1, Y + y, X + 4 + w + 1, Y + y + TextHeight * 0.8f));
                        }
                        CaretUpdate = false;
                        CaretVisible = !CaretVisible;
                    }
                }
                else
                {
                    // On dessine la barre après le texte qui clignotte si CaretUpdate est true
                    if(CaretUpdate == true)
                    {
                        if (CaretVisible)
                        {
                            MeasureText(font, "T");
                            float y = (Height - TextHeight) / 2f;
                            renderer.DrawColor = Theme.TextFieldForeground;
                            renderer.RenderLine(new Line(X + 4 + 1, Y + y, X + 4 + 1, Y + y + TextHeight * 0.8f));
                        }
                        CaretUpdate = false;
                        CaretVisible = !CaretVisible;
                    }
                }                
            }
            
            // On dessine la bordure
            renderer.DrawColor = OnMouseOver ? Theme.TextFieldBorderOnOver : Theme.TextFieldBorder;
            renderer.RenderRect(new FRect(X, Y, Width, Height));
        }
    }
}