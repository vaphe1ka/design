using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Lab5Variant6Shilin
{
    /// <summary>
    /// Корневой объект каталога: список записей, используемый как источник данных DataGrid.
    /// </summary>
    [Serializable]
    [XmlRoot("SongCatalog")]
    public class SongCatalog
    {
        /// <summary>Список записей каталога и источник данных таблицы.</summary>
        [XmlElement("Songs")]
        public List<Song> Items { get; set; }

        public SongCatalog()
        {
            Items = new List<Song>();
        }
    }
}
