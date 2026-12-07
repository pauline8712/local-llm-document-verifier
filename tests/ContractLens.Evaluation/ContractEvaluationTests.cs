using System.Text.Json;
using ContractLens.Core.Documents;
using ContractLens.Core.Schemas;
using ContractLens.Infrastructure.TextExtraction;
using Xunit.Abstractions;

namespace ContractLens.Evaluation;

public class ContractEvaluationTests(ITestOutputHelper output)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public async Task Evaluate_AllContracts_PrintsScore()
    {
        var summarizer = TestEnvironment.CreateSummarizer();
        var folder = Path.Combine(TestEnvironment.RepoRoot, "data", "contracts");
        var totals = new Dictionary<FieldOutcome, int>();
        var totalFields = 0;

        output.WriteLine($"{"Document",-24} {"Correct",8} {"Missed",8} {"Halluc.",8} {"Wrong",8}");

        foreach (var textFile in Directory.GetFiles(folder, "*.txt").Order())
        {
            // Arrange: read the contract and its ground truth
            var expectedJson = await File.ReadAllTextAsync(Path.ChangeExtension(textFile, ".json"));
            var expected = JsonSerializer.Deserialize<ExpectedContract>(expectedJson, JsonOptions)!;

            var document = new SourceDocument
            {
                FileName = Path.GetFileName(textFile),
                Type = DocumentType.Contract,
                Chunks = TextChunker.Split(await File.ReadAllTextAsync(textFile))
            };

            // Act: run the LLM and compare with the ground truth
            var actual = await summarizer.SummarizeAsync<ContractSummary>(document);
            var result = ContractEvaluator.Compare(expected, actual);

            // Report: one row per document, then the fields that were not correct
            int Count(FieldOutcome o) => result.Values.Count(v => v == o);
            output.WriteLine($"{Path.GetFileNameWithoutExtension(textFile),-24} " +
                             $"{Count(FieldOutcome.Correct) + "/" + result.Count,8} " +
                             $"{Count(FieldOutcome.Missed),8} {Count(FieldOutcome.Hallucinated),8} {Count(FieldOutcome.Wrong),8}");

            foreach (var (field, outcome) in result.Where(r => r.Value != FieldOutcome.Correct))
                output.WriteLine($"    {field}: {outcome}");

            // Show the LLM answer for documents with errors, to see what went wrong
            if (result.Values.Any(v => v != FieldOutcome.Correct))
            {
                var json = JsonSerializer.Serialize(actual, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
                output.WriteLine($"    AI answer: {json}");
            }

            foreach (var outcome in result.Values)
                totals[outcome] = totals.GetValueOrDefault(outcome) + 1;
            totalFields += result.Count;
        }

        var correct = totals.GetValueOrDefault(FieldOutcome.Correct);
        output.WriteLine("");
        output.WriteLine($"TOTAL: {correct}/{totalFields} correct ({100.0 * correct / totalFields:F0} %), " +
                         $"{totals.GetValueOrDefault(FieldOutcome.Hallucinated)} hallucinations");
    }
}