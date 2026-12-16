namespace DotNetPerformanceLab.Workloads.Serialization;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never, GenerationMode = JsonSourceGenerationMode.Default)]
[JsonSerializable(typeof(DataRow))]
[JsonSerializable(typeof(DataRow[]))]
[JsonSerializable(typeof(DataSnapshot))]
public sealed partial class LabJsonContext : JsonSerializerContext;
