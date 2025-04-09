using System;

namespace FileUpload.Models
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

        /// <summary>
        /// Fájlméret a legnagyobb byte méretben
        /// </summary>
        public string HumanReadableSize => ToBytesCount(Size);

        /// <summary>
        /// Tároló azonosító
        /// </summary>
        public Guid StorageId => ToStorageId(Path);

        /// <summary>
        /// Legnagyobb byte méret kiszámítása
        /// </summary>
        /// <param name="size">Méret</param>
        /// <returns>Legnagyobb byte méret</returns>
        private static string ToBytesCount(long size)
        {
            const int unit = 1024;

            if (size < unit)
            {
                return size + " B";
            }

            var exp = (int) (Math.Log(size) / Math.Log(unit));

            return $"{size / Math.Pow(unit, exp):##.##} {"KMGTPE"[exp - 1]}B";
        }

        /// <summary>
        /// Tároló azonosító kinyerése
        /// </summary>
        /// <param name="path">Elérési út</param>
        /// <exception cref="ArgumentNullException">Ha nincs az elérési út megadva</exception>
        /// <returns>Tároló azonosító</returns>
        private static Guid ToStorageId(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentNullException(nameof(path));
            }

            var arr = path.Split(System.IO.Path.DirectorySeparatorChar);

            var length = arr.Length;

            if (length > 0 && length - 2 > 0)
            {
                return new Guid(arr[length - 2]);
            }

            return Guid.Empty;
        }
    }
}
