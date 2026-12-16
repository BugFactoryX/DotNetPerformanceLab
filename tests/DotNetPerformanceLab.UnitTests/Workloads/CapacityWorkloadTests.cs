namespace DotNetPerformanceLab.UnitTests.Workloads;

public sealed class CapacityWorkloadTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(16)]
    [InlineData(4100)]
    public void PresizingPreservesTheOrderAndValuesOfListAndDictionaryEntries(int size)
    {
        var input = SequenceWorkload.CreateInput(size);
        var listDefault = CapacityWorkload.BuildList(input, presize: false);
        var listSized = CapacityWorkload.BuildList(input, presize: true);
        var dictionaryDefault = CapacityWorkload.BuildDictionary(input, presize: false);
        var dictionarySized = CapacityWorkload.BuildDictionary(input, presize: true);

        Assert.Equal(input, listDefault);
        Assert.Equal(input, listSized);
        Assert.Equal(size, listSized.Capacity);
        Assert.Equal(size, dictionaryDefault.Count);
        Assert.Equal(size, dictionarySized.Count);
        for (var index = 0; index < input.Length; index++)
        {
            Assert.Equal(input[index], dictionaryDefault[index]);
            Assert.Equal(input[index], dictionarySized[index]);
        }
    }
}
