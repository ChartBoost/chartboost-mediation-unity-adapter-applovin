using Chartboost.Mediation.AppLovin;
using Chartboost.Testing;
using NUnit.Framework;

namespace Chartboost.Tests
{
    internal class AppLovinAdapterTests
    {
        [Test]
        public void Identity() => AdapterContract.AssertIdentity("applovin", "AppLovin", AppLovinAdapter.AdapterUnityVersion,
            AppLovinAdapter.PartnerIdentifier, AppLovinAdapter.PartnerDisplayName, AppLovinAdapter.AdapterNativeVersion, AppLovinAdapter.PartnerSDKVersion);

        [Test]
        public void TestModeKeepsItsValue()
            => AdapterContract.AssertKeeps(() => AppLovinAdapter.TestMode, value => AppLovinAdapter.TestMode = value, true, false);

        [Test]
        public void MuteAudioKeepsItsValue()
            => AdapterContract.AssertKeeps(() => AppLovinAdapter.MuteAudio, value => AppLovinAdapter.MuteAudio = value, true, false);

        [Test]
        public void VerboseLoggingKeepsItsValue()
            => AdapterContract.AssertKeeps(() => AppLovinAdapter.VerboseLogging, value => AppLovinAdapter.VerboseLogging = value, true, false);
    }
}
