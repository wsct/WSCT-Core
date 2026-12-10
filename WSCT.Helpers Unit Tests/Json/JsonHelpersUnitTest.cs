using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using NUnit.Framework;

namespace WSCT.Helpers.Json
{
    [TestFixture]
    public class JsonHelpersUnitTest
    {
        private sealed class SamplePayload
        {
            public string Name { get; set; } = string.Empty;
            public int Count { get; set; }
            public List<string> Tags { get; set; } = new();
        }

        private string _testDirectory = string.Empty;

        [SetUp]
        public void SetUp()
        {
            _testDirectory = Path.Combine(Path.GetTempPath(), "WSCT.JsonHelpersUnitTest", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_testDirectory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, recursive: true);
            }
        }

        [Test]
        public void WriteToJsonStringShouldSerializeCompactByDefault()
        {
            var payload = new SamplePayload { Name = "Test", Count = 42, Tags = ["a", "b"] };

            var json = payload.WriteToJsonString();

            Assert.That(json, Is.EqualTo("{\"Name\":\"Test\",\"Count\":42,\"Tags\":[\"a\",\"b\"]}"));
        }

        [Test]
        public void WriteToJsonStringShouldSerializeIndentedWhenRequested()
        {
            var payload = new SamplePayload { Name = "Test", Count = 1, Tags = ["x"] };

            var json = payload.WriteToJsonString(indented: true);

            Assert.That(json, Does.Contain(Environment.NewLine));
            Assert.That(json, Does.Contain("  \"Name\": \"Test\""));
        }

        [Test]
        public void WriteToJsonStringShouldSerializeNullAsJsonNull()
        {
            SamplePayload? payload = null;

            var json = payload.WriteToJsonString();

            Assert.That(json, Is.EqualTo("null"));
        }

        [Test]
        public void WriteToJsonStringShouldRespectCustomJsonSerializerOptions()
        {
            var payload = new SamplePayload { Name = "Test", Count = 7, Tags = ["one"] };
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            var json = payload.WriteToJsonString(options);

            Assert.That(json, Is.EqualTo("{\"name\":\"Test\",\"count\":7,\"tags\":[\"one\"]}"));
        }

        [Test]
        public void CreateFromJsonStringShouldDeserializeValidJson()
        {
            const string json = "{\"Name\":\"Card\",\"Count\":3,\"Tags\":[\"t0\",\"t1\"]}";

            var result = json.CreateFromJsonString<SamplePayload>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Card"));
            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.Tags, Is.EqualTo(new[] { "t0", "t1" }));
        }

        [Test]
        public void CreateFromJsonStringShouldReturnNullForJsonNullLiteral()
        {
            var result = "null".CreateFromJsonString<SamplePayload>();

            Assert.That(result, Is.Null);
        }

        [Test]
        public void CreateFromJsonStringShouldRespectCustomJsonSerializerOptions()
        {
            const string json = "{\"name\":\"Card\",\"count\":9,\"tags\":[\"iso\"]}";
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var result = json.CreateFromJsonString<SamplePayload>(options);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Card"));
            Assert.That(result.Count, Is.EqualTo(9));
            Assert.That(result.Tags, Is.EqualTo(new[] { "iso" }));
        }

        [Test]
        public void CreateFromJsonStreamShouldDeserializeAndDisposeStream()
        {
            const string json = "{\"Name\":\"Streamed\",\"Count\":5,\"Tags\":[\"s\"]}";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

            var result = stream.CreateFromJsonStream<SamplePayload>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Streamed"));
            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(stream.CanRead, Is.False);
        }

        [Test]
        public void CreateFromJsonStreamWithOptionsShouldDeserializeAndDisposeStream()
        {
            const string json = "{\"name\":\"Streamed\",\"count\":6,\"tags\":[]}";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var result = stream.CreateFromJsonStream<SamplePayload>(options);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Streamed"));
            Assert.That(result.Count, Is.EqualTo(6));
            Assert.That(stream.CanRead, Is.False);
        }

        [Test]
        public void CreateFromJsonPersistentStreamShouldDeserializeAndKeepStreamOpen()
        {
            const string json = "{\"Name\":\"Persistent\",\"Count\":10,\"Tags\":[\"p\"]}";
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

            var result = stream.CreateFromJsonPersistentStream<SamplePayload>();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Persistent"));
            Assert.That(result.Count, Is.EqualTo(10));
            Assert.That(stream.CanRead, Is.True);
        }

        [Test]
        public void CreateFromJsonPersistentStreamWithOptionsShouldDeserializeAndKeepStreamOpen()
        {
            const string json = "{\"name\":\"Persistent\",\"count\":11,\"tags\":[]}";
            using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var result = stream.CreateFromJsonPersistentStream<SamplePayload>(options);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Persistent"));
            Assert.That(result.Count, Is.EqualTo(11));
            Assert.That(stream.CanRead, Is.True);
        }

        [Test]
        public void WriteToJsonFileAndCreateFromJsonFileShouldRoundTrip()
        {
            var filePath = Path.Combine(_testDirectory, "roundtrip.json");
            var payload = new SamplePayload { Name = "FilePayload", Count = 99, Tags = ["alpha", "beta"] };

            payload.WriteToJsonFile(filePath, indented: true);
            var rawContent = File.ReadAllText(filePath);
            var loaded = filePath.CreateFromJsonFile<SamplePayload>();

            Assert.That(rawContent, Does.Contain(Environment.NewLine));
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded!.Name, Is.EqualTo("FilePayload"));
            Assert.That(loaded.Count, Is.EqualTo(99));
            Assert.That(loaded.Tags, Is.EqualTo(new[] { "alpha", "beta" }));
        }

        [Test]
        public void WriteToJsonFileAndCreateFromJsonFileShouldRespectCustomOptions()
        {
            var filePath = Path.Combine(_testDirectory, "options.json");
            var payload = new SamplePayload { Name = "Custom", Count = 12, Tags = ["c"] };
            var writeOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var readOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            payload.WriteToJsonFile(filePath, writeOptions);
            var rawContent = File.ReadAllText(filePath);
            var loaded = filePath.CreateFromJsonFile<SamplePayload>(readOptions);

            Assert.That(rawContent, Does.Contain("\"name\":\"Custom\""));
            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded!.Name, Is.EqualTo("Custom"));
            Assert.That(loaded.Count, Is.EqualTo(12));
        }

        [Test]
        public void WriteToJsonFileShouldTruncateExistingLongerFile()
        {
            var filePath = Path.Combine(_testDirectory, "truncate.json");
            var longPayload = new SamplePayload
            {
                Name = new string('A', 200),
                Count = 1000,
                Tags = ["long-tag-1", "long-tag-2", "long-tag-3"]
            };
            var shortPayload = new SamplePayload { Name = "B", Count = 1, Tags = [] };

            longPayload.WriteToJsonFile(filePath, indented: true);
            shortPayload.WriteToJsonFile(filePath, indented: false);

            var loaded = filePath.CreateFromJsonFile<SamplePayload>();

            Assert.That(loaded, Is.Not.Null);
            Assert.That(loaded!.Name, Is.EqualTo("B"));
            Assert.That(loaded.Count, Is.EqualTo(1));
            Assert.That(loaded.Tags, Is.Empty);
        }
    }
}
