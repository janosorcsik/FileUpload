using System;

namespace FileUpload.BackEnd.Models
{
    /// <summary>
    /// Fájl letöltését tartalmazó osztály definíciója
    /// </summary>
    public class DownloadFile
    {
        /// <summary>
        /// Tároló azonosító
        /// </summary>
        public Guid StorageId { get; set; }

        /// <summary>
        /// Féjl neve
        /// </summary>
        public string FileName { get; set; }
    }
}
