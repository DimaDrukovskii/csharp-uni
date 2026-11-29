using System.Xml.Serialization;
using TextTask;

namespace TextTask.Tests;

public class XmlExportTests
{
    [Fact]
    public void Save_WritesWordsAndPunctuation()
    {
        Text text = TextParser.Parse("Cat sleeps.");
        string path = Path.GetTempFileName();

        try
        {
            XmlExporter.Save(text, path);

            string xml = File.ReadAllText(path);

            Assert.Contains("Cat", xml);
            Assert.Contains("sleeps", xml);
            Assert.Contains("xsi:type=\"Word\"", xml);
            Assert.Contains("xsi:type=\"Punctuation\"", xml);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Save_EscapesSpecialCharacters()
    {
        Text text = TextParser.Parse("Tom & Jerry.");
        string path = Path.GetTempFileName();

        try
        {
            XmlExporter.Save(text, path);

            Assert.Contains("&amp;", File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Save_ProducesXmlThatCanBeDeserializedBack()
    {
        Text text = TextParser.Parse("Cat sat on a mat.");
        string path = Path.GetTempFileName();

        try
        {
            XmlExporter.Save(text, path);

            var serializer = new XmlSerializer(typeof(Text));
            using var reader = new StreamReader(path);
            var restored = (Text)serializer.Deserialize(reader)!;

            Assert.Equal("Cat sat on a mat.", Assert.Single(restored.Sentences).ToString());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Save_DoesNotWriteLineNumbersOrComputedProperties()
    {
        Text text = TextParser.Parse("Cat.");
        string path = Path.GetTempFileName();

        try
        {
            XmlExporter.Save(text, path);

            string xml = File.ReadAllText(path);

            Assert.DoesNotContain("Line", xml);
            Assert.DoesNotContain("WordCount", xml);
            Assert.DoesNotContain("IsQuestion", xml);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
