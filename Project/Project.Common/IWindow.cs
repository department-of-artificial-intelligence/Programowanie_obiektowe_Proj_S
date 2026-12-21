
namespace Project.Common
{
    public interface IWindow
    {
        public object DataConext { get; set; }
        public bool? ShowDialog();
        public void Show();
        public bool? DialogResuklt { get; set; }
    }

}
