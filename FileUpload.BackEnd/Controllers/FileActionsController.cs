using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;
using FileUpload.BackEnd.ActionResults;
using FileUpload.BackEnd.Models;
using FileUpload.BackEnd.Properties;
using Force.Crc32;

namespace FileUpload.BackEnd.Controllers
{
    /// <summary>
    /// FileActions controller definíciója
    /// </summary>
    [RoutePrefix("api/fileactions")]
    public class FileActionsController : ApiController
    {
        /// <summary>
        /// Storage azonosítók lekérése
        /// </summary>
        /// <returns>Storagfe azonosító lista</returns>
        [HttpGet]
        [Route("storages")]
        [ResponseType(typeof(Guid))]
        public IEnumerable<Guid> GetStorageIds() => new List<Guid>
        {
            new Guid("472adc73-3e75-4a05-b4fd-a5f0c0eebcb0"),
            new Guid("53a2bb71-7a9a-4b9a-8fbf-ce61c53d39a9"),
            new Guid("6ebaed90-8157-4d32-a924-1bc2a457fdcc"),
            new Guid("1481b30f-3daf-4b28-872e-494b44982612"),
            new Guid("c0872fde-b4b9-4b84-a9df-39f31fc468f7")
        };

        /// <summary>
        /// Feltöltött fájlok listájának lekérése
        /// </summary>
        /// <returns>FilePath lista</returns>
        [HttpGet]
        [Route("uploaded")]
        [ResponseType(typeof(FilePath))]
        public IQueryable<FilePath> GetUploadedFiles()
        {
            Directory.CreateDirectory(Settings.Default.MergedFilesFolderPath);

            return Directory.GetFiles(Settings.Default.MergedFilesFolderPath, "*.*", SearchOption.AllDirectories)
                .Select(x => new FilePath
                {
                    Path = x,
                    Name = Path.GetFileName(x),
                    Size = new FileInfo(x).Length
                }).AsQueryable();
        }

        /// <summary>
        /// Fájl letöltése
        /// </summary>
        /// <param name="downloadFile">Letöltendő fájl adatai</param>
        /// <exception cref="ArgumentNullException">Ha nincs a tároló azonosító vagy a fájl neve megadva</exception>
        /// <returns>Letöltendő fájl</returns>
        [HttpGet]
        [Route("download")]
        [ResponseType(typeof(FileResult))]
        public IHttpActionResult DownloadFile([FromUri] DownloadFile downloadFile)
        {
            if (downloadFile == null)
            {
                throw new ArgumentNullException(nameof(downloadFile));
            }

            if (downloadFile.StorageId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(downloadFile.StorageId));
            }

            if (string.IsNullOrEmpty(downloadFile.FileName))
            {
                throw new ArgumentNullException(nameof(downloadFile.FileName));
            }

            string filePath = GetUploadedFiles()
                .Where(x => x.Path.Contains(downloadFile.StorageId.ToString())
                            && x.Name == downloadFile.FileName)
                .Select(x => x.Path)
                .FirstOrDefault();

            return File.Exists(filePath) ? new FileResult(filePath) : (IHttpActionResult) NotFound();
        }

        /// <summary>
        /// Fájlrészlet feltöltése
        /// </summary>
        /// <param name="uploadData">Feltöltendő fájl adatai</param>
        /// <exception cref="ArgumentNullException">Ha nincs a tároló azonosító vagy a fájl neve megadva</exception>
        /// <returns>JSON válasz a sikerességről vagy sikertelenségről</returns>
        [HttpPost]
        [Route("upload")]
        public async Task<IHttpActionResult> UploadFileAsync([FromUri] UploadData uploadData)
        {
            bool done = false;
            bool needFileContent = false;

            if (uploadData == null)
            {
                throw new ArgumentNullException(nameof(uploadData));
            }

            if (string.IsNullOrEmpty(uploadData.FileName))
            {
                throw new ArgumentNullException(nameof(uploadData.FileName));
            }

            if (uploadData.StorageId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(uploadData.StorageId));
            }

            var stream = HttpContext.Current.Request.InputStream;

            var tempStoragePath = Path.Combine(Settings.Default.TempFolderPath, uploadData.StorageId.ToString());

            Directory.CreateDirectory(tempStoragePath);

            var chunkFilePath = Path.Combine(tempStoragePath,
                    $"{uploadData.FileName}.chunk_{uploadData.Crc32}_{uploadData.CurrentChunkNumber}");

            if (stream.Length == 0)
            {
                // ha nincs ilyen fájl, akkor kérjük a tartalmát is
                if (!File.Exists(chunkFilePath))
                {
                    needFileContent = true;
                }
            }
            else
            {
                // ha nincs ilyen fájl, akkor kiírjuk a lemezre
                if (!File.Exists(chunkFilePath))
                {
                    //töröljük a rossz darabokat
                    var oldChunkFilePaths = GetChunkPaths(uploadData.StorageId, uploadData.FileName)
                        .Where(x => x.Index == uploadData.CurrentChunkNumber).Select(x => x.Path).ToList();

                    foreach (var oldChunkPath in oldChunkFilePaths)
                    {
                        File.Delete(oldChunkPath);
                    }

                    var bytes = Crc32Checker(stream, uploadData.Crc32);

                    await WriteChunk(chunkFilePath, bytes).ConfigureAwait(false);
                }
            }

            if (!needFileContent && uploadData.CurrentChunkNumber == uploadData.TotalChunksCount)
            {
                //méretcsökkentés esetén maradhatnak plusz darabok, ezeket töröljük
                var wrongChunkFilePaths = GetChunkPaths(uploadData.StorageId, uploadData.FileName)
                    .Where(x => x.Index > uploadData.TotalChunksCount).Select(x => x.Path).ToList();

                foreach (var wrongChunkPath in wrongChunkFilePaths)
                {
                    File.Delete(wrongChunkPath);
                }

                await MergeAndDeleteFilesAsync(uploadData.StorageId, uploadData.FileName, uploadData.TotalCrc32)
                    .ConfigureAwait(false);

                done = true;
            }

            return Json(new {success = true, needFileContent, done});
        }

        /// <summary>
        /// Részletek elérési útja
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="sendedCrc32">Elküldött CRC32 kód</param>
        /// <exception cref="ArgumentNullException">Ha nincs a stream vagy a hibaüzenet megadva</exception>
        /// <returns>Beolvasott byte tömb</returns>
        private static byte[] Crc32Checker(Stream stream, uint sendedCrc32)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            var crc32 = CalculateCrc(stream, true);

            if (crc32.Code == sendedCrc32)
            {
                return crc32.Data;
            }

            throw new Exception("Az elküldött és kapott fájlrészlet nem egyezik meg.");
        }

        /// <summary>
        /// Fájlok összefűzése és törlése
        /// </summary>
        /// <param name="fileName">Fájl neve</param>
        /// <param name="totalCrc32">Fájl teljes CRC32 kódja</param>
        /// <param name="storageId">Tároló azonosító</param>
        /// <exception cref="ArgumentNullException">Ha nincs a tároló azonosító vagy a fájl neve megadva</exception>
        private async Task MergeAndDeleteFilesAsync(Guid storageId, string fileName, uint totalCrc32)
        {
            if (storageId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(storageId));
            }

            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            var chunkedfilePaths = GetChunkPaths(storageId, fileName).OrderBy(x => x.Index).Select(x => x.Path)
                .ToList();

            var mergedStoragePath = Path.Combine(Settings.Default.MergedFilesFolderPath, storageId.ToString());

            Directory.CreateDirectory(mergedStoragePath);

            var mergedFilePath = Path.Combine(mergedStoragePath, fileName);

            using (var file = File.Create(mergedFilePath))
            {
                foreach (var chunkPath in chunkedfilePaths)
                {
                    using (var stream = File.OpenRead(chunkPath))
                    {
                        await stream.CopyToAsync(file).ConfigureAwait(false);
                    }
                }
            }

            var crc32 = CalculateCrcFromFile(mergedFilePath);

            if (crc32.Code != totalCrc32)
            {
                File.Delete(mergedFilePath);

                throw new Exception("Az elküldött és kapott fájl nem egyezik meg.");
            }

            foreach (var chunkPath in chunkedfilePaths)
            {
                File.Delete(chunkPath);
            }
        }

        /// <summary>
        /// Részletek elérési útja
        /// </summary>
        /// <param name="fileName">Fájl neve</param>
        /// <param name="storageId">Tároló azonosító</param>
        /// <returns>Részlet elérési út lista</returns>
        /// <exception cref="ArgumentNullException">Ha nincs a tároló azonosító vagy a fájl neve megadva</exception>
        private static IEnumerable<ChunkPath> GetChunkPaths(Guid storageId, string fileName)
        {
            if (storageId == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(storageId));
            }

            if (string.IsNullOrEmpty(fileName))
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            var lastNumbers = new Regex(@"\d+", RegexOptions.RightToLeft);

            var tempStoragePath = Path.Combine(Settings.Default.TempFolderPath, storageId.ToString());

            return Directory.GetFiles(tempStoragePath)
                .Where(x => x.Contains($"{fileName}.chunk_"))
                .Select(x => new ChunkPath
                {
                    Path = x,
                    Index = int.Parse(lastNumbers.Match(x).Value)
                });
        }

        /// <summary>
        /// Fájlrészlet lemezre írása
        /// </summary>
        /// <param name="chunkFilePath">Fájlrészlet elérési útja</param>
        /// <param name="bytes">Kiirandó fájltartalom</param>
        /// <returns>Részlet elérési út lista</returns>
        /// <exception cref="ArgumentNullException">Ha nincs az elérési út vagy a fájltartalom megadva</exception>
        private async Task WriteChunk(string chunkFilePath, byte[] bytes)
        {
            if (string.IsNullOrEmpty(chunkFilePath))
            {
                throw new ArgumentNullException(nameof(chunkFilePath));
            }

            if (bytes == null)
            {
                throw new ArgumentNullException(nameof(bytes));
            }

            using (var file = File.Create(chunkFilePath))
            {
                await file.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false);
            }
        }

        /// <summary>
        /// Crc adatok kiszámítása elérési útból
        /// </summary>
        /// <param name="path">Elérési útja</param>
        /// <returns>Crc32 model</returns>
        private static Crc32Data CalculateCrcFromFile(string path)
        {
            using (var f = File.OpenRead(path))
            {
                return CalculateCrc(f);
            }
        }

        /// <summary>
        /// Crc adatok kiszámítása streamből
        /// </summary>
        /// <param name="stream">Stream</param>
        /// <param name="withData">Szükséges-e az adattartalom</param>
        /// <returns>Crc32 model</returns>
        private static Crc32Data CalculateCrc(Stream stream, bool withData = false)
        {
            uint crc = 0u;
            byte[] bytes = new byte[0];

            using (var br = new BinaryReader(stream))
            {
                var buffer = new byte[65536];

                while (true)
                {
                    var count = br.Read(buffer, 0, buffer.Length);

                    if (count == 0)
                    {
                        break;
                    }

                    crc = Crc32Algorithm.Append(crc, buffer, 0, count);
                }

                if (withData)
                {
                    // pozició visszaállítása az elejére
                    br.BaseStream.Position = 0;
                    bytes = br.ReadBytes((int)stream.Length);
                }
            }

            return new Crc32Data
            {
                Code = crc,
                Data = bytes
            };
        }
    }
}
