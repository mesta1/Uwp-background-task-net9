using Windows.ApplicationModel.Background;
using Windows.UI.Xaml.Controls;

namespace App1
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a <see cref="Frame">.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
            RegisterTask();
        }

        static void RegisterTask()
        {
            foreach (var task in BackgroundTaskRegistration.AllTasks)
            {
                if (task.Value.Name.Equals("ToastBGTask"))
                {
                    task.Value.Unregister(true);
                    System.Diagnostics.Debug.WriteLine("find registered task and canceled");
                    break;
                }
            }


            var builder = new BackgroundTaskBuilder
            {
                Name = "ToastBGTask",
                TaskEntryPoint = "RuntimeComponent1.ToastBGTask"
            };
            builder.SetTrigger(new TimeTrigger(15, false));

            _ = builder.Register();

        }
    }
}
