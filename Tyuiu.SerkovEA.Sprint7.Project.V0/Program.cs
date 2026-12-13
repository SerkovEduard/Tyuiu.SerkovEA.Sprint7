namespace Tyuiu.SerkovEA.Sprint7.Project.V0
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMain()); // <-- ÈÑÏÐÀÂËÅÍÎ ÇÄÅÑÜ
        }
    }
}