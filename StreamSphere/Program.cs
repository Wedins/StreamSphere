using StreamSphere.Data;

namespace StreamSphere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new StreamSphereDbContext();
            Menu menu = new Menu();
            GetTitle getTitle = new GetTitle();

            menu.ShowMainMenu();

            //getTitle.FilterTitle();
            //getTitle.GetAllTitles();
            //getTitle.FilterTitle();
            //getTitle.GetActor();
        }
    }
}
