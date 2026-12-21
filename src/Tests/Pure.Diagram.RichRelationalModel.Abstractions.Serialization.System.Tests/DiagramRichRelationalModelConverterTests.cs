using System.Text.Json;
using System.Text.Json.Serialization;
using Pure.Diagram.Model;
using Pure.Diagram.RichRelationalModel.HashCodes;
using Pure.Primitives.Abstractions.Serialization.System;
using Pure.Primitives.Random.String;
using Char = Pure.Primitives.Char.Char;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.RichRelationalModel.Abstractions.Serialization.System.Tests;

public sealed record DiagramRichRelationalModelConverterTests
{
    private readonly JsonSerializerOptions _options;

    public DiagramRichRelationalModelConverterTests()
    {
        _options = new JsonSerializerOptions();

        foreach (JsonConverter converter in new PrimitiveConverters())
        {
            _options.Converters.Add(converter);
        }

        foreach (
            JsonConverter converter in new DiagramRichRelationalModelAbstractionsConverters()
        )
        {
            _options.Converters.Add(converter);
        }

        _options.WriteIndented = true;
        _options.NewLine = "\n";
    }

    private const string RichDiagramJson = """
        {
          "Id": "0f8a4c1e-2b3d-4e5f-8a6b-7c8d9e0f1a2b",
          "Title": "Sales",
          "Description": "By region",
          "TypeId": "1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d",
          "Type": {
            "Id": "2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e",
            "Name": "pie"
          },
          "Series": [
            {
              "Id": "3c4d5e6f-7a8b-4c9d-0e1f-2a3b4c5d6e7f",
              "DiagramId": "0f8a4c1e-2b3d-4e5f-8a6b-7c8d9e0f1a2b",
              "Label": "Region",
              "Source": "region",
              "Color": "#FF0000"
            },
            {
              "Id": "4d5e6f7a-8b9c-4d0e-1f2a-3b4c5d6e7f8a",
              "DiagramId": "0f8a4c1e-2b3d-4e5f-8a6b-7c8d9e0f1a2b",
              "Label": "Revenue",
              "Source": "revenue",
              "Color": "#00FF00"
            }
          ]
        }
        """;

    private static IDiagramRichRelationalModel RichDiagram()
    {
        Guid id = new Guid(
            global::System.Guid.Parse("0f8a4c1e-2b3d-4e5f-8a6b-7c8d9e0f1a2b")
        );

        return new DiagramRichRelationalModel(
            id,
            new String("Sales"),
            new String("By region"),
            new Guid(global::System.Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d")),
            new DiagramTypeRichRelationalModel(
                new Guid(
                    global::System.Guid.Parse("2b3c4d5e-6f7a-4b8c-9d0e-1f2a3b4c5d6e")
                ),
                new String("pie")
            ),
            [
                new DiagramSeriesRichRelationalModel(
                    new Guid(
                        global::System.Guid.Parse("3c4d5e6f-7a8b-4c9d-0e1f-2a3b4c5d6e7f")
                    ),
                    id,
                    new String("Region"),
                    new String("region"),
                    new String("#FF0000")
                ),
                new DiagramSeriesRichRelationalModel(
                    new Guid(
                        global::System.Guid.Parse("4d5e6f7a-8b9c-4d0e-1f2a-3b4c5d6e7f8a")
                    ),
                    id,
                    new String("Revenue"),
                    new String("revenue"),
                    new String("#00FF00")
                ),
            ]
        );
    }

    [Fact]
    public void WriteRichPartsUnchanged()
    {
        Assert.Equal(RichDiagramJson, JsonSerializer.Serialize(RichDiagram(), _options));
    }

    [Fact]
    public void ReadPreviouslyWrittenJson()
    {
        Assert.True(
            new DiagramRichRelationalModelHash(RichDiagram()).SequenceEqual(
                new DiagramRichRelationalModelHash(
                    JsonSerializer.Deserialize<IDiagramRichRelationalModel>(
                        RichDiagramJson,
                        _options
                    )!
                )
            )
        );
    }

    [Fact]
    public void Write()
    {
        Guid id = new Guid();
        RandomString title = new RandomString(new Char('a'), new Char('z'));
        RandomString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        RandomString typeName = new RandomString(new Char('a'), new Char('z'));
        DiagramTypeRichRelationalModel type = new DiagramTypeRichRelationalModel(
            typeId,
            typeName
        );

        Guid seriesId = new Guid();
        Guid seriesDiagramId = new Guid();
        RandomString seriesLabel = new RandomString(new Char('a'), new Char('z'));
        RandomString seriesSource = new RandomString(new Char('a'), new Char('z'));
        RandomString seriesColor = new RandomString(new Char('a'), new Char('z'));
        DiagramSeriesRichRelationalModel series = new DiagramSeriesRichRelationalModel(
            seriesId,
            seriesDiagramId,
            seriesLabel,
            seriesSource,
            seriesColor
        );

        IDiagramRichRelationalModel diagram = new DiagramRichRelationalModel(
            id,
            title,
            description,
            typeId,
            type,
            [series]
        );

        string serialized = JsonSerializer.Serialize(diagram, _options);

        Assert.Equal(
            $$"""
            {
              "Id": "{{id.GuidValue}}",
              "Title": "{{title.TextValue}}",
              "Description": "{{description.TextValue}}",
              "TypeId": "{{typeId.GuidValue}}",
              "Type": {
                "Id": "{{typeId.GuidValue}}",
                "Name": "{{typeName.TextValue}}"
              },
              "Series": [
                {
                  "Id": "{{seriesId.GuidValue}}",
                  "DiagramId": "{{seriesDiagramId.GuidValue}}",
                  "Label": "{{seriesLabel.TextValue}}",
                  "Source": "{{seriesSource.TextValue}}",
                  "Color": "{{seriesColor.TextValue}}"
                }
              ]
            }
            """,
            serialized
        );
    }

    [Fact]
    public void Read()
    {
        Guid id = new Guid();
        RandomString title = new RandomString(new Char('a'), new Char('z'));
        RandomString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        RandomString typeName = new RandomString(new Char('a'), new Char('z'));

        Guid seriesId = new Guid();
        Guid seriesDiagramId = new Guid();
        RandomString seriesLabel = new RandomString(new Char('a'), new Char('z'));
        RandomString seriesSource = new RandomString(new Char('a'), new Char('z'));
        RandomString seriesColor = new RandomString(new Char('a'), new Char('z'));

        IDiagramRichRelationalModel expected = new DiagramRichRelationalModel(
            id,
            title,
            description,
            typeId,
            new DiagramTypeRichRelationalModel(typeId, typeName),
            [
                new DiagramSeriesRichRelationalModel(
                    seriesId,
                    seriesDiagramId,
                    seriesLabel,
                    seriesSource,
                    seriesColor
                ),
            ]
        );

        string input = $$"""
            {
              "Id": "{{id.GuidValue}}",
              "Title": "{{title.TextValue}}",
              "Description": "{{description.TextValue}}",
              "TypeId": "{{typeId.GuidValue}}",
              "Type": {
                "Id": "{{typeId.GuidValue}}",
                "Name": "{{typeName.TextValue}}"
              },
              "Series": [
                {
                  "Id": "{{seriesId.GuidValue}}",
                  "DiagramId": "{{seriesDiagramId.GuidValue}}",
                  "Label": "{{seriesLabel.TextValue}}",
                  "Source": "{{seriesSource.TextValue}}",
                  "Color": "{{seriesColor.TextValue}}"
                }
              ]
            }
            """;

        Assert.True(
            new DiagramRichRelationalModelHash(expected).SequenceEqual(
                new DiagramRichRelationalModelHash(
                    JsonSerializer.Deserialize<IDiagramRichRelationalModel>(
                        input,
                        _options
                    )!
                )
            )
        );
    }

    [Fact]
    public void RoundTrip()
    {
        IDiagramRichRelationalModel diagram = new DiagramRichRelationalModel(
            new Guid(),
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z')),
            new Guid(),
            new DiagramTypeRichRelationalModel(
                new Guid(),
                new RandomString(new Char('a'), new Char('z'))
            ),
            [
                new DiagramSeriesRichRelationalModel(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
            ]
        );

        IDiagramRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IDiagramRichRelationalModel>(
                JsonSerializer.Serialize(diagram, _options),
                _options
            )!;

        Assert.True(
            new DiagramRichRelationalModelHash(diagram).SequenceEqual(
                new DiagramRichRelationalModelHash(deserialized)
            )
        );
    }

    [Fact]
    public void WriteNoSeries()
    {
        Guid id = new Guid();
        RandomString title = new RandomString(new Char('a'), new Char('z'));
        RandomString description = new RandomString(new Char('a'), new Char('z'));

        Guid typeId = new Guid();
        RandomString typeName = new RandomString(new Char('a'), new Char('z'));

        IDiagramRichRelationalModel diagram = new DiagramRichRelationalModel(
            id,
            title,
            description,
            typeId,
            new DiagramTypeRichRelationalModel(typeId, typeName),
            []
        );

        string serialized = JsonSerializer.Serialize(diagram, _options);

        Assert.Equal(
            $$"""
            {
              "Id": "{{id.GuidValue}}",
              "Title": "{{title.TextValue}}",
              "Description": "{{description.TextValue}}",
              "TypeId": "{{typeId.GuidValue}}",
              "Type": {
                "Id": "{{typeId.GuidValue}}",
                "Name": "{{typeName.TextValue}}"
              },
              "Series": []
            }
            """,
            serialized
        );
    }

    [Fact]
    public void RoundTripMultipleSeries()
    {
        IDiagramRichRelationalModel diagram = new DiagramRichRelationalModel(
            new Guid(),
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z')),
            new Guid(),
            new DiagramTypeRichRelationalModel(
                new Guid(),
                new RandomString(new Char('a'), new Char('z'))
            ),
            [
                new DiagramSeriesRichRelationalModel(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
                new DiagramSeriesRichRelationalModel(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
                new DiagramSeriesRichRelationalModel(
                    new Guid(),
                    new Guid(),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
            ]
        );

        IDiagramRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IDiagramRichRelationalModel>(
                JsonSerializer.Serialize(diagram, _options),
                _options
            )!;

        Assert.True(
            new DiagramRichRelationalModelHash(diagram).SequenceEqual(
                new DiagramRichRelationalModelHash(deserialized)
            )
        );
    }

    [Fact]
    public void WritePlainTypeAsRichType()
    {
        Guid id = new Guid();
        RandomString title = new RandomString(new Char('a'), new Char('z'));
        RandomString description = new RandomString(new Char('a'), new Char('z'));
        Guid typeId = new Guid();
        DiagramSeriesRichRelationalModel series = new DiagramSeriesRichRelationalModel(
            new Guid(),
            id,
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z'))
        );

        Assert.Equal(
            JsonSerializer.Serialize<IDiagramRichRelationalModel>(
                new DiagramRichRelationalModel(
                    id,
                    title,
                    description,
                    typeId,
                    new DiagramTypeRichRelationalModel(typeId, new String("pie")),
                    [series]
                ),
                _options
            ),
            JsonSerializer.Serialize<IDiagramRichRelationalModel>(
                new DiagramRichRelationalModel(
                    id,
                    title,
                    description,
                    typeId,
                    new PieDiagramType(),
                    [series]
                ),
                _options
            )
        );
    }

    [Fact]
    public void RoundTripPlainTypeAsRichTypeWithDiagramTypeId()
    {
        Guid id = new Guid();
        RandomString title = new RandomString(new Char('a'), new Char('z'));
        RandomString description = new RandomString(new Char('a'), new Char('z'));
        Guid typeId = new Guid();

        IDiagramRichRelationalModel deserialized =
            JsonSerializer.Deserialize<IDiagramRichRelationalModel>(
                JsonSerializer.Serialize<IDiagramRichRelationalModel>(
                    new DiagramRichRelationalModel(
                        id,
                        title,
                        description,
                        typeId,
                        new PieDiagramType(),
                        []
                    ),
                    _options
                ),
                _options
            )!;

        Assert.True(
            new DiagramRichRelationalModelHash(
                new DiagramRichRelationalModel(
                    id,
                    title,
                    description,
                    typeId,
                    new DiagramTypeRichRelationalModel(typeId, new String("pie")),
                    []
                )
            ).SequenceEqual(new DiagramRichRelationalModelHash(deserialized))
        );
    }

    [Fact]
    public void WritePlainSeriesThrows()
    {
        Guid id = new Guid();
        Guid typeId = new Guid();

        IDiagramRichRelationalModel diagram = new DiagramRichRelationalModel(
            id,
            new RandomString(new Char('a'), new Char('z')),
            new RandomString(new Char('a'), new Char('z')),
            typeId,
            new DiagramTypeRichRelationalModel(
                typeId,
                new RandomString(new Char('a'), new Char('z'))
            ),
            [
                new DiagramSeriesRichRelationalModel(
                    new Guid(),
                    id,
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
                new DiagramSeries(
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z')),
                    new RandomString(new Char('a'), new Char('z'))
                ),
            ]
        );

        JsonException exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Serialize(diagram, _options)
        );

        Assert.Equal(
            "Cannot write a diagram series without an Id: "
                + "every series must be an IDiagramSeriesRichRelationalModel.",
            exception.Message
        );
    }

    [Fact]
    public void WritePlainTypeAndPlainSeriesThrows()
    {
        IDiagramRichRelationalModel diagram = new DiagramRichRelationalModel(
            new Guid(),
            new String("Sales"),
            new String("By region"),
            new Guid(),
            new PieDiagramType(),
            [
                new DiagramSeries(
                    new String("Region"),
                    new String("region"),
                    new String("#FF0000")
                ),
            ]
        );

        JsonException exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Serialize(diagram, _options)
        );

        Assert.Equal(
            "Cannot write a diagram series without an Id: "
                + "every series must be an IDiagramSeriesRichRelationalModel.",
            exception.Message
        );
    }
}
