using Chartboost.Editor;
using Chartboost.Mediation.AppLovin;
using NUnit.Framework;

namespace Chartboost.Mediation.AppLovin.Tests.Editor
{
    internal class VersionValidator
    {
        private const string UnityPackageManagerPackageName = "com.chartboost.mediation.unity.adapter.applovin";
        private const string NuGetPackageName = "Chartboost.CSharp.Mediation.Unity.Adapter.AppLovin";
        
        [Test]
        public void ValidateVersion() 
            => VersionCheck.ValidateVersions(UnityPackageManagerPackageName, NuGetPackageName, AppLovinAdapter.AdapterUnityVersion);
    }
}
