namespace TapItUp.Game;

/// <summary>
/// Forces landscape on Android and iOS. Does nothing on desktop platforms.
/// </summary>
public static class ScreenOrientationLock
{
    public static bool IsLandscapeLocked { get; private set; }

    public static void LockLandscape()
    {
        IsLandscapeLocked = true;
        Apply();
    }

    public static void Release()
    {
        if (!IsLandscapeLocked) return;

        IsLandscapeLocked = false;
        Apply();
    }

    private static void Apply()
    {
#if ANDROID
        var activity = Platform.CurrentActivity;
        if (activity != null)
        {
            activity.RequestedOrientation = IsLandscapeLocked
                ? Android.Content.PM.ScreenOrientation.SensorLandscape
                : Android.Content.PM.ScreenOrientation.Unspecified;
        }
#elif IOS && !MACCATALYST
        if (OperatingSystem.IsIOSVersionAtLeast(16))
        {
            var controller = Platform.GetCurrentUIViewController();
            controller?.SetNeedsUpdateOfSupportedInterfaceOrientations();

            var scene = controller?.View?.Window?.WindowScene;
            var mask = IsLandscapeLocked
                ? UIKit.UIInterfaceOrientationMask.Landscape
                : UIKit.UIInterfaceOrientationMask.AllButUpsideDown;

            scene?.RequestGeometryUpdate(
                new UIKit.UIWindowSceneGeometryPreferencesIOS(mask),
                error => System.Diagnostics.Debug.WriteLine($"Orientation change failed: {error.LocalizedDescription}"));
        }
        else
        {
            if (IsLandscapeLocked)
            {
                UIKit.UIDevice.CurrentDevice.SetValueForKey(
                    Foundation.NSNumber.FromInt32((int)UIKit.UIInterfaceOrientation.LandscapeRight),
                    new Foundation.NSString("orientation"));
            }

            UIKit.UIViewController.AttemptRotationToDeviceOrientation();
        }
#endif
    }
}
