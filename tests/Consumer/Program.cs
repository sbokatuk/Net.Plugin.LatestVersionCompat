using System;
using Plugin.LatestVersion;

#if ANDROID
using Android.App;
using Android.OS;

[Activity(Name = "com.sbokatuk.latestversion.test.MainActivity", Label = "LatestVersion package test", MainLauncher = true, Exported = true)]
public class MainActivity : Activity
{
    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        VerifyPlatform.Run();
        Android.Util.Log.Info("LatestVersionTest", "LatestVersion consumer passed");
        Finish();
    }
}
#else
VerifyPlatform.Run();
Console.WriteLine("LatestVersion consumer passed");
#endif

static class VerifyPlatform
{
    public static void Run()
    {
#if ANDROID || IOS
        if (!CrossLatestVersion.IsSupported || CrossLatestVersion.Current.InstalledVersionNumber != "1.2.3")
            throw new InvalidOperationException("The platform implementation did not return this app's installed version.");
#else
        if (CrossLatestVersion.IsSupported)
            throw new InvalidOperationException("The neutral assembly reported platform support.");
        try
        {
            _ = CrossLatestVersion.Current;
            throw new InvalidOperationException("The neutral assembly returned a platform implementation.");
        }
        catch (NotImplementedException) { }
#endif
    }
}
