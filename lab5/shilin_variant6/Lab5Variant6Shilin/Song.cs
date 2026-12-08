using System;
using System.Xml.Serialization;

namespace Lab5Variant6Shilin
{
    /// <summary>
    /// Одна запись каталога. Публичные свойства соответствуют элементам XML и столбцам DataGrid.
    /// </summary>
    [Serializable]
    public class Song
    {
        /// <summary>Название композиции.</summary>
        [XmlElement("Title")]
        public string Title { get; set; }

        /// <summary>Автор композиции.</summary>
        [XmlElement("Author")]
        public string Author { get; set; }

        /// <summary>Исполнитель композиции.</summary>
        [XmlElement("Performer")]
        public string Performer { get; set; }

        /// <summary>Жанр композиции.</summary>
        [XmlElement("Genre")]
        public string Genre { get; set; }

        /// <summary>Год выпуска.</summary>
        [XmlElement("Year")]
        public int Year { get; set; }
    }
}
