using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileSystemApp.AppData
{
    public class FileEntry
    {
        /// <summary>
        /// Получает или задает название файла.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Получает или задает путь к файлу.
        /// </summary>
        public string FullPath { get; set; }
        /// <summary>
        /// Получает или задает тип элемента. True - если папка, false - файл.
        /// </summary>
        public bool IsDirectory { get; set; }

        /// <summary>
        /// Получает или задает размер файла.
        /// </summary>
        public long Size { get; set; }
        /// <summary>
        /// Получает или задает дату и время последнего редактирования.
        /// </summary>
        public DateTime LasModified { get; set; }


        /// <summary>
        /// Получает иконку для элемента.
        /// </summary>
        public string Icon
        {
            get
            {
                return IsDirectory == true ? "📂" : "📄";
            }
        }
        /// <summary>
        /// Получает размер файла в формате строки.
        /// </summary>
        public string SizeText
        {
            get
            {
                return IsDirectory == true ? "<Папка>" : $"{Size:N0} Б";
            }
        }
        /// <summary>
        /// Получает дату и время последнего редактирования в формате строки.
        /// </summary>
        public string DateText
        {
            get
            {
                return LasModified.ToString("dd.MM.yyyy HH:mm");
            }
        }
    }
}
