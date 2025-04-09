namespace FileUpload.BackEnd.Models
{
    /// <summary>
    /// Fájlrészlet elérést tartalmazó osztály definíciója
    /// </summary>
    public class ChunkPath
    {
        /// <summary>
        /// Elérési út
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Elérési út sorszáma
        /// </summary>
        public int Index { get; set; }
    }
}
