using System.Reflection;

namespace Tests;

public class TestDeserializer
{
    readonly TypeDeserializer _deserializer = new();


    [Test]
    public void String()
    {
        var result = _deserializer.Deserialize("String");
        Assert.That(result, Is.EqualTo(typeof(string)));
    }

    [Test]
    public void Nullable()
    {
        var result = _deserializer.Deserialize("Nullable(Boolean)");
        Assert.That(result, Is.EqualTo(typeof(bool?)));
    }

    [Test]
    public void Arrays()
    {
        var result = _deserializer.Deserialize("Array(String)");
        Assert.That(result, Is.EqualTo(typeof(string[])));
    }

    [Test]
    public void ArraysPreserveRankInAllFormats()
    {
        var arrays = new[]
        {
            typeof(int[,]),
            typeof(int[,,]),
            typeof(int).MakeArrayType(1),
            typeof(string[]),
            typeof(string[,,,]),
        };

        foreach (var format in Enum.GetValues(typeof(Formats)).Cast<Formats>())
        foreach (var type in arrays)
        {
            var serialized = TypeSerializer.Serialize(type, format);
            Assert.That(_deserializer.Deserialize(serialized), Is.EqualTo(type),
                $"Failed to round-trip {type} using {format}: {serialized}");
        }
    }

    [Test]
    public void Dictionary()
    {
        var result = _deserializer.Deserialize("Dictionary(Int32-String)");
        Assert.That(result, Is.EqualTo(typeof(Dictionary<int, string>)));
    }

    [Test]
    public void DictionaryOpen()
    {
        var result = _deserializer.Deserialize("Dictionary(-)");
        Assert.That(result, Is.EqualTo(typeof(Dictionary<,>)));
    }

    [Test]
    public void ListOpen()
    {
        var result = _deserializer.Deserialize("List()");
        Assert.That(result, Is.EqualTo(typeof(List<>)));
    }

    [Test]
    public void Many()
    {
        var result = _deserializer.DeserializeMany("Nullable(Boolean)-Dictionary(Int32-String)");
        Assert.That(result, Is.EqualTo(new[] { typeof(bool?), typeof(Dictionary<int, string>) }));
    }

    [Test]
    public void ManyOpen()
    {
        var result = _deserializer.DeserializeMany("List()-Dictionary(-)");
        Assert.That(result, Is.EqualTo(new[] { typeof(List<>), typeof(Dictionary<,>) }));
    }

    [Test]
    public void ManyNullable()
    {
        var result = _deserializer.DeserializeMany("Int32--String");
        Assert.That(result, Is.EqualTo(new[] { typeof(int), null, typeof(string) }));
    }

    [Test]
    public void Custom()
    {
        var deserializer = new TypeDeserializer(
            Assembly.GetExecutingAssembly().GetTypes());

        var result = deserializer.Deserialize("List(IEnumerable(CustomClass))");
        Assert.That(result, Is.EqualTo(typeof(List<IEnumerable<CustomClass>>)));
    }

    [Test]
    public void ManyGenerics()
    {
        var result = _deserializer.Deserialize("Dictionary(String-Dictionary(Int32-Nullable(Int32)))");
        Assert.That(result, Is.EqualTo(typeof(Dictionary<string, Dictionary<int, int?>>)));
    }

    [Test]
    public void Void()
    {
        var result = _deserializer.Deserialize("Void");
        Assert.That(result, Is.EqualTo(typeof(void)));
    }
}
