using System;

namespace FileUpload.BackEnd.Models
{
    /// <summary>
    /// Feltöltendő fájl adatait tartalmazó osztály definíciója
    /// </summary>
    public class UploadData
    {
        /// <summary>
        /// Fájlnév
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// Aktuális részlet száma
        /// </summary>
        public int CurrentChunkNumber { get; set; }

        /// <summary>
        /// Részletek száma
        /// </summary>
        public int TotalChunksCount { get; set; }

        /// <summary>
        /// Crc32 kód
        /// </summary>
        public uint Crc32 { get; set; }

        /// <summary>
        /// Tároló azonosító
        /// </summary>
        public Guid StorageId { get; set; }

        /// <summary>
        /// Teljes Crc32 kód
        /// </summary>
        public uint TotalCrc32 { get; set; }
    }
}
