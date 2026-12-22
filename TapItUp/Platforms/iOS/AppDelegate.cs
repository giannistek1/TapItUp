using Foundation;
using TapItUp.Game;
using UIKit;

namespace TapItUp
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        [Export("application:supportedInterfaceOrientationsForWindow:")]
        public UIInterfaceOrientationMask GetSupportedInterfaceOrientations(UIApplication application, UIWindow? forWindow)
        {
            if (ScreenOrientationLock.IsLandscapeLocked)
                return UIInterfaceOrientationMask.Landscape;

            return UIDevice.CurrentDevice.UserInterfaceIdiom == UIUserInterfaceIdiom.Pad
                ? UIInterfaceOrientationMask.All
                : UIInterfaceOrientationMask.AllButUpsideDown;
        }
    }
}
