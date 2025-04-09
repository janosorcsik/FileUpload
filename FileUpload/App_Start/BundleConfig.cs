using System.Web.Optimization;

namespace FileUpload
{
    /// <summary>
    /// Bundel config
    /// </summary>
    public static class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        /// <summary>
        /// Bundle registration
        /// </summary>
        /// <param name="bundles">Bundle-ök</param>
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                "~/Scripts/bootstrap.js"));

            bundles.Add(new ScriptBundle("~/bundles/MVCGrid").Include(
                "~/Scripts/MvcGrid/mvc-grid.js"));

            bundles.Add(new ScriptBundle("~/bundles/md5").Include(
                "~/Scripts/md5.js"));

            bundles.Add(new ScriptBundle("~/bundles/fileUpload").Include(
                "~/Scripts/fileUpload.js"));

            bundles.Add(new ScriptBundle("~/bundles/progressbar").Include(
                "~/Scripts/bootstrap-progressbar.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                "~/Content/bootstrap.css",
                "~/Content/bootstrap-theme.css",
                "~/Content/bootstrap-progressbar.css",
                "~/Content/MvcGrid/mvc-grid.css",
                "~/Content/Site.css"));

#if (!DEBUG)
            BundleTable.EnableOptimizations = true;
#endif
        }
    }
}
