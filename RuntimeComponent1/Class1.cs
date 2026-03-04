using System.Diagnostics;
using Windows.ApplicationModel.Background;
using Windows.UI.Notifications;

namespace RuntimeComponent1
{
    public sealed partial class ToastBGTask : IBackgroundTask
    {
        /// <summary>
        /// 程序入口点
        /// </summary>
        /// <param name="taskInstance"></param>
        public void Run(IBackgroundTaskInstance taskInstance)
        {
            Debug.WriteLine($"后台任务：{taskInstance.Task.Name}启动中……");

            SendToast();

        }

        private static void SendToast()
        {
            var toastXml = ToastNotificationManager.GetTemplateContent(ToastTemplateType.ToastImageAndText02);
            var textElements = toastXml.GetElementsByTagName("text");
            textElements[0].AppendChild(toastXml.CreateTextNode("A WinUI3 toast example"));
            textElements[1].AppendChild(toastXml.CreateTextNode("If you got this, it's working!"));
            ToastNotification notification = new(toastXml);
            ToastNotificationManager.CreateToastNotifier().Show(notification);
        }
    }
}
