using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Reports;

namespace ActivityEnumBenchmark;


[MemoryDiagnoser]
public class DeserializationBenchmark
{
    const string json = """
            {
                "channelId":"msteams",
                "id":"12345",
                "type":"message",
                "text":"Hello!"
            }
            """;

    [Benchmark]
    public ActivityEnumsOptions.LiteralEnums.AnActivityDefinition DeserializeLiteralEnums()
    {
        return ActivityEnumsOptions.LiteralEnums.AnActivityDefinition.FromJsonString(json)!;
    }

    [Benchmark]
    public ActivityEnumsOptions.SmartEnum.AnActivityDefinition DeserializeSmartEnum()
    {
        return ActivityEnumsOptions.SmartEnum.AnActivityDefinition.FromJsonString(json)!;
    }

    [Benchmark]
    public ActivityEnumsOptions.CustomStringEnum.AnActivityDefinition DeserializeCustomStringEnum()
    {
        return ActivityEnumsOptions.CustomStringEnum.AnActivityDefinition.FromJsonString(json)!;
    }

    [Benchmark]
    public ActivityEnumsOptions.EnumRecord.AnActivityDefinition DeserializeEnumRecord()
    {
        return ActivityEnumsOptions.EnumRecord.AnActivityDefinition.FromJsonString(json)!;
    }

    [Benchmark]
    public ActivityEnumsOptions.Classic.AnActivityDefinition DeserializeClassicEnum()
    {
        return ActivityEnumsOptions.Classic.AnActivityDefinition.FromJsonString(json)!;
    }
}

public class Program
{
    private static void Main(string[] args)
    {
        Summary summary = BenchmarkDotNet.Running.BenchmarkRunner.Run<DeserializationBenchmark>();
    }
}