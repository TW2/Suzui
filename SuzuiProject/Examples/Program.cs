using CSDL;

namespace Examples
{
    public static class Program
    {
        private static Examples.MyFrame? s_frm;

        public static void Main(string[] args)
        {
            Init.RunOnMainThread(Run, $"Test on {Platform.Name}", true);
            if(s_frm != null) s_frm.Free(); // recommended
            Init.Quit(); // important!!!
        }

        private static void Run(object? userdata)
        {
            s_frm = new Examples.MyFrame((string)userdata!, 1900, 1000);
            s_frm.Show();
        }
    }
}
