namespace FileUpload.BackEnd.Models
{
    /// <summary>
    /// Fájl elérést tartalmazó osztály definíciója
    /// </summary>
    public class FilePath
    {
        /// <summary>
        /// Elérési út
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Fájlnév
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Fájlméret
        /// </summary>
        public long Size { get; set; }
    }
}
