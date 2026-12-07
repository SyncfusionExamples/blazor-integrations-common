using Syncfusion.Blazor;

namespace BlazorWebApp.Client
{
    public class SyncfusionLocalizer : ISyncfusionStringLocalizer
    {
        public string GetText ( string key )
        {
            return this.ResourceManager.GetString(key);
        }

        public System.Resources.ResourceManager ResourceManager
        {
            get
            {
                // Replace the ApplicationNamespace with your application name.
                return BlazorWebApp.Client.Resources.SfResources.ResourceManager;
            }
        }
    }
}
