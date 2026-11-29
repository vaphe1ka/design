using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Lab4Variant6Shilin
{
    // Хранение данных отделено от логики пользовательского интерфейса.
    internal static class SongXmlStorage
    {
        internal const string DataSetName = "SongCatalog";
        internal const string TableName = "Songs";

        /// <summary>
        /// Создаёт таблицу песен с типизированными столбцами.
        /// </summary>
        internal static DataTable CreateTable()
        {
            DataTable table = new DataTable(TableName);
            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Author", typeof(string));
            table.Columns.Add("Performer", typeof(string));
            table.Columns.Add("Genre", typeof(string));
            table.Columns.Add("Year", typeof(int));
            foreach (DataColumn column in table.Columns)
            {
                column.AllowDBNull = false;
            }

            return table;
        }

        /// <summary>
        /// Записывает таблицу во внешний XML-файл посредством DataSet.
        /// </summary>
        internal static void Save(DataTable table, string path)
        {
            using (DataSet dataSet = new DataSet(DataSetName))
            {
                // Копия позволяет передать таблицу в DataSet без изменения оригинала.
                dataSet.Tables.Add(table.Copy());
                dataSet.WriteXml(path, XmlWriteMode.IgnoreSchema);
            }
        }

        /// <summary>
        /// Загружает и проверяет все записи из XML до изменения таблицы интерфейса.
        /// </summary>
        internal static DataTable Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("XML-файл не найден.", path);
            }

            // Запрещаем внешние сущности и проверяем структуру каталога.
            XmlReaderSettings settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };

            XDocument document;
            using (XmlReader reader = XmlReader.Create(path, settings))
            {
                document = XDocument.Load(reader);
            }

            string[] fields = { "Title", "Author", "Performer", "Genre", "Year" };
            XElement root = document.Root;
            if (root == null || root.Name != DataSetName)
            {
                throw new InvalidDataException("Выбранный файл не является каталогом песен.");
            }

            foreach (XElement song in root.Elements())
            {
                if (song.Name != TableName || song.Elements().Count() != fields.Length ||
                    fields.Any(field => song.Elements(field).Count() != 1))
                {
                    throw new InvalidDataException("Неверная структура записи песни.");
                }

                foreach (string field in fields)
                {
                    XElement element = song.Element(field);
                    if (element.HasElements || string.IsNullOrWhiteSpace(element.Value))
                    {
                        throw new InvalidDataException("В XML обнаружено пустое или некорректное поле: " + field);
                    }
                }

                int year;
                if (!int.TryParse(song.Element("Year").Value, NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out year) || year < 1 || year > 9999)
                {
                    throw new InvalidDataException("Год выпуска должен быть целым числом от 1 до 9999.");
                }
            }

            using (DataSet dataSet = new DataSet(DataSetName))
            {
                // DataSet получает заранее известную схему и читает только данные.
                dataSet.Tables.Add(CreateTable());
                using (XmlReader reader = document.CreateReader())
                {
                    dataSet.ReadXml(reader, XmlReadMode.IgnoreSchema);
                }

                DataTable songs = dataSet.Tables[TableName];
                if (songs.Rows.Count != root.Elements().Count())
                {
                    throw new InvalidDataException("Не удалось прочитать все записи каталога.");
                }

                return songs.Copy();
            }
        }
    }
}
