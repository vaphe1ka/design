using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Lab5Variant6Shilin
{
    /// <summary>
    /// Сериализация и десериализация каталога в отдельном от интерфейса классе.
    /// </summary>
    internal static class SongXmlStorage
    {
        internal static bool IsValid(Song song)
        {
            return song != null &&
                !string.IsNullOrWhiteSpace(song.Title) &&
                !string.IsNullOrWhiteSpace(song.Author) &&
                !string.IsNullOrWhiteSpace(song.Performer) &&
                !string.IsNullOrWhiteSpace(song.Genre) &&
                song.Year >= 1 && song.Year <= 9999;
        }

        internal static SongCatalog Load(string path)
        {
            var serializer = new XmlSerializer(typeof(SongCatalog));
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };

            // Не принимаем неизвестные элементы, чтобы не потерять данные при чтении.
            serializer.UnknownElement += (sender, e) =>
            {
                throw new InvalidDataException("Неизвестный элемент XML: " + e.Element.Name);
            };

            SongCatalog catalog;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = XmlReader.Create(stream, settings))
            {
                catalog = (SongCatalog)serializer.Deserialize(reader);
            }

            Validate(catalog);
            return catalog;
        }

        internal static void Save(SongCatalog catalog, string path)
        {
            Validate(catalog);
            var serializer = new XmlSerializer(typeof(SongCatalog));

            // Сначала сериализуем в память, затем записываем полный документ.
            using (var buffer = new MemoryStream())
            {
                serializer.Serialize(buffer, catalog);
                File.WriteAllBytes(path, buffer.ToArray());
            }
        }

        private static void Validate(SongCatalog catalog)
        {
            if (catalog == null || catalog.Items == null)
            {
                throw new InvalidDataException("Файл не содержит каталог песен.");
            }

            foreach (Song song in catalog.Items)
            {
                if (!IsValid(song))
                {
                    throw new InvalidDataException("Запись содержит пустые поля или некорректный год выпуска.");
                }
            }
        }
    }
}
