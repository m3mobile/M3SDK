using Android.Content;
using Android.OS;
using M3Sdk.Xamarin.Internal;
using M3Sdk.Xamarin.Startup;

namespace M3Sdk.Xamarin.Tests
{
    public class StartUpConfigApiTests
    {
        [Theory]
        [InlineData("8.1.2")]
        [InlineData("8.1.3")]
        public void SaveAndApplySendOnlyTheirTargetedActions(string installedVersion)
        {
            var context = new Context(installedVersion);
            var api = new StartUpConfigApi(context, new M3SdkGuard(context), "8.1.2");
            var extras = new Bundle();
            extras.PutString("setting", "option");
            extras.PutInt("volume_media", 4);
            extras.PutBoolean("volume_vibrator", true);
            extras.PutString("test_text", "sample");
            extras.PutStringArray("test_array", new[] { "a", "b" });

            api.SaveStartUpConfig("volume", extras);
            var save = Assert.Single(context.Broadcasts);
            Assert.Equal("com.android.server.startupservice.config.save", save.Action);
            Assert.Equal("com.m3.startup", save.Package);
            Assert.Equal("volume", Assert.IsType<string>(save.Extras["setting"]));
            Assert.Equal(4, Assert.IsType<int>(save.Extras["volume_media"]));
            Assert.True(Assert.IsType<bool>(save.Extras["volume_vibrator"]));
            Assert.Equal("sample", Assert.IsType<string>(save.Extras["test_text"]));
            Assert.Equal(new[] { "a", "b" }, Assert.IsType<string[]>(save.Extras["test_array"]));
            Assert.Equal("option", extras.Values["setting"]);

            context.Broadcasts.Clear();
            api.ApplyStartUpConfig();
            var apply = Assert.Single(context.Broadcasts);
            Assert.Equal("com.android.server.startupservice.config.apply", apply.Action);
            Assert.Equal("com.m3.startup", apply.Package);
            Assert.Empty(apply.Extras);
        }

        [Theory]
        [InlineData("8.1.1")]
        [InlineData(null)]
        public void BothCallsRejectOlderOrMissingStartUpEvenWithoutStrictMode(string installedVersion)
        {
            var context = new Context(installedVersion);
            var api = new StartUpConfigApi(context, new M3SdkGuard(context), "8.1.2");

            Assert.Throws<UnsatisfiedVersionException>(() => api.SaveStartUpConfig("volume", new Bundle()));
            Assert.Throws<UnsatisfiedVersionException>(() => api.ApplyStartUpConfig());
            Assert.Empty(context.Broadcasts);
        }

        [Fact]
        public void BothCallsRejectUntilTheReleaseMinimumIsConfirmed()
        {
            var context = new Context("8.1.3");
            var api = new StartUpConfigApi(context, new M3SdkGuard(context));

            Assert.Throws<UnsatisfiedVersionException>(() => api.SaveStartUpConfig("volume", new Bundle()));
            Assert.Throws<UnsatisfiedVersionException>(() => api.ApplyStartUpConfig());
            Assert.Empty(context.Broadcasts);
        }
    }
}
