using System;
using System.Collections.Generic;
using Android.Content.PM;
using Android.OS;

namespace Android.OS
{
    public sealed class Bundle
    {
        internal Dictionary<string, object> Values { get; } = new Dictionary<string, object>();

        public void PutString(string key, string value) => Values[key] = value;
        public void PutInt(string key, int value) => Values[key] = value;
        public void PutBoolean(string key, bool value) => Values[key] = value;
        public void PutStringArray(string key, string[] value) => Values[key] = value;
        public bool GetBoolean(string key, bool fallback) =>
            Values.TryGetValue(key, out var value) && value is bool flag ? flag : fallback;
    }
}

namespace Android.Content
{
    internal sealed class Context
    {
        internal Context(string installedVersion)
        {
            PackageManager = new PackageManager(installedVersion);
        }

        public string PackageName => "test.client";
        public PackageManager PackageManager { get; }
        internal List<Intent> Broadcasts { get; } = new List<Intent>();

        public void SendBroadcast(Intent intent) => Broadcasts.Add(intent);
    }

    internal sealed class Intent
    {
        internal Intent(string action) { Action = action; }

        internal string Action { get; }
        internal string Package { get; private set; }
        internal Dictionary<string, object> Extras { get; } = new Dictionary<string, object>();

        public void SetPackage(string package) => Package = package;
        public void PutExtra(string key, string value) => Extras[key] = value;

        public void PutExtras(Bundle bundle)
        {
            foreach (var entry in bundle.Values)
                Extras[entry.Key] = entry.Value;
        }
    }
}

namespace Android.Content.PM
{
    internal enum PackageInfoFlags { MetaData }

    internal sealed class PackageManager
    {
        private readonly string _installedVersion;

        internal PackageManager(string installedVersion) { _installedVersion = installedVersion; }

        public ApplicationInfo GetApplicationInfo(string packageName, PackageInfoFlags flags) =>
            new ApplicationInfo();

        public PackageInfo GetPackageInfo(string packageName, PackageInfoFlags flags)
        {
            if (packageName != "com.m3.startup" || _installedVersion == null)
                throw new NameNotFoundException();
            return new PackageInfo { VersionName = _installedVersion };
        }

        internal sealed class NameNotFoundException : Exception { }
    }

    internal sealed class PackageInfo
    {
        public string VersionName { get; set; }
    }

    internal sealed class ApplicationInfo
    {
        public Bundle MetaData { get; } = new Bundle();
    }
}

namespace M3Sdk.Xamarin.Internal
{
    internal static class DeviceModelDetector
    {
        internal static DeviceModel Current => DeviceModel.Unknown;
    }
}
