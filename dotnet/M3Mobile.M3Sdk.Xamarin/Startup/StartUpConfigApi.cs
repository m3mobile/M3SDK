using System;
using Android.Content;
using Android.OS;
using M3Sdk.Xamarin.Internal;

namespace M3Sdk.Xamarin.Startup
{
    /// <summary>Saves and applies StartUp configuration requests.</summary>
    public sealed class StartUpConfigApi
    {
        // Fill in when the first StartUp release supporting both actions is confirmed.
        private const string MinimumVersion = "";
        private readonly Context _context;
        private readonly M3SdkGuard _guard;
        private readonly string _minimumVersion;

        internal StartUpConfigApi(Context context, M3SdkGuard guard, string minimumVersion = MinimumVersion)
        {
            _context = context;
            _guard = guard;
            _minimumVersion = minimumVersion;
        }

        /// <summary>Saves a configuration request for a subsequent apply call.</summary>
        public void SaveStartUpConfig(string setting, Bundle extras)
        {
            if (setting == null)
                throw new ArgumentNullException(nameof(setting));
            if (extras == null)
                throw new ArgumentNullException(nameof(extras));

            _guard.AssertStartUpConfigVersion(nameof(SaveStartUpConfig), _minimumVersion);
            new ConfigRequest(_context, Constants.StartUp.RequestConfigSave, setting, extras).Request();
        }

        /// <summary>Requests execution of the saved StartUp configuration.</summary>
        public void ApplyStartUpConfig()
        {
            _guard.AssertStartUpConfigVersion(nameof(ApplyStartUpConfig), _minimumVersion);
            new ConfigRequest(_context, Constants.StartUp.RequestConfigApply).Request();
        }

        private sealed class ConfigRequest : BroadcastRequester
        {
            private readonly string _setting;
            private readonly Bundle _extras;

            internal ConfigRequest(Context context, string action, string setting = null, Bundle extras = null)
                : base(context)
            {
                RequestAction = action;
                _setting = setting;
                _extras = extras;
            }

            protected override string RequestAction { get; }
            protected override string TargetPackage => Constants.StartUp.PackageName;
            protected override string TypeKey => _setting == null ? string.Empty : Constants.StartUp.TypeSetting;
            protected override string TypeValue => _setting;
            protected override Bundle CreateExtras() => _extras;
        }
    }
}
