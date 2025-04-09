namespace FileUpload.BackEnd.Models
{
    /// <summary>
    /// CRC adatokat tartalmazó osztály definíciója
    /// </summary>
    public class Crc32Data
    {
        /// <summary>
        /// Kód
        /// </summary>
        public uint Code { get; set; }

        /// <summary>
        /// Adattartalom
        /// </summary>
        public byte[] Data { get; set; }
    }
}