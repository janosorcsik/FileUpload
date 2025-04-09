using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using FileUpload.Attributes;
using FileUpload.Models;
using FileUpload.Properties;

namespace FileUpload.Controllers
{
    /// <summary>
    /// Home controller definíciója
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Fájl feltöltő
        /// </summary>
        /// <returns>Fájl feltöltő view</returns>
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.MustHashComputing = true;

            return View();
        }

        /// <summary>
        /// Konténer adatok lekérése
        /// </summary>
        /// <param name="fileName">Hibaüzenet</param>
        /// <param name="hash">Hibaüzenet</param>
        /// <param name="description">Hibaüzenet</param>
        /// <param name="fileType">Fájl típusa: 1 - audió, 2 - videó, 3 - felirat</param>
        /// <returns>Konténeradatok</returns>
        [HttpPost]
        public ActionResult GetContainerData(string fileName, string hash, string description, int fileType)
        {
            bool success = true;
            string mediaContainerGuid = "472adc73-3e75-4a05-b4fd-a5f0c0eebcb0";
            string mediaContainerFileName = "472adc73-3e75-4a05-b4fd-a5f0c0eebcb0" + System.IO.Path.GetExtension(fileName);
            string errorMessage = string.Empty;

            try
            {
                //itt meghívjuk a szervizt, ami visszaadja a containert és a fájl nevét
            }
            catch (Exception ex)
            {
                success = false;
                errorMessage = ex.Message;
            }
            
            return Json(new { success, mediaContainerGuid, mediaContainerFileName, errorMessage });
        }

        /// <summary>
        /// Feltöltött fájlok listája
        /// </summary>
        /// <returns>Feltöltött fájlok listája view</returns>
        [HttpGet]
        public ActionResult UploadedFiles()
        {
            return View();
        }

        /// <summary>
        /// Feltöltött fájlok listájának lekrése
        /// </summary>
        /// <returns>Feltöltött fájlok listája partial view</returns>
        [HttpGet]
        [AjaxOnly]
        public async Task<ActionResult> UploadedFilesGrid()
        {
            IQueryable<FilePath> files = Enumerable.Empty<FilePath>().AsQueryable();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(Settings.Default.APIHost);

                HttpResponseMessage response =
                    await client.GetAsync($"{Settings.Default.APIRoutePrefix}/{Settings.Default.UploadedFilesRoute}").ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                {
                    files = response.Content.ReadAsAsync<IEnumerable<FilePath>>().Result.AsQueryable();
                }
            }

            return PartialView("_UploadedFilesGrid", files);
        }
    }
}
