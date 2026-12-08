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
        [XmlElement("Title")]
        public string Title { get; set; }

        [XmlElement("Author")]
        public string Author { get; set; }

        [XmlElement("Performer")]
        public string Performer { get; set; }

        [XmlElement("Genre")]
        public string Genre { get; set; }

        [XmlElement("Year")]
        public int Year { get; set; }
    }
}
