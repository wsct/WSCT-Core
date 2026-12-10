using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;

namespace WSCT.Helpers.Json
{
    public static class JsonHelpers
    {
        private static readonly JsonSerializerOptions DefaultOptions = new();
        private static readonly JsonSerializerOptions IndentedOptions = new() { WriteIndented = true };

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON stream.
        /// The stream is safely disposed by the method.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="stream">JSON source stream.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="stream"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonStream<T>(this Stream stream)
        {
            return stream.CreateFromJsonStream<T>(DefaultOptions);
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON stream.
        /// The stream is safely disposed by the method.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="stream">JSON source stream.</param>
        /// <param name="options">Options to control deserialization behavior.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="stream"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonStream<T>(this Stream stream, JsonSerializerOptions? options)
        {
            ArgumentNullException.ThrowIfNull(stream);

            using (stream)
            {
                return JsonSerializer.Deserialize<T>(stream, options ?? DefaultOptions)!;
            }
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON stream.
        /// Warning: the stream is not closed and must be disposed by the caller.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="stream">JSON source stream.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="stream"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonPersistentStream<T>(this Stream stream)
        {
            return stream.CreateFromJsonPersistentStream<T>(DefaultOptions);
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON stream.
        /// Warning: the stream is not closed and must be disposed by the caller.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="stream">JSON source stream.</param>
        /// <param name="options">Options to control deserialization behavior.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="stream"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonPersistentStream<T>(this Stream stream, JsonSerializerOptions? options)
        {
            ArgumentNullException.ThrowIfNull(stream);

            return JsonSerializer.Deserialize<T>(stream, options ?? DefaultOptions)!;
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON string.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="json">JSON source string.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="json"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonString<T>(this string json)
        {
            return json.CreateFromJsonString<T>(DefaultOptions);
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON string.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="json">JSON source string.</param>
        /// <param name="options">Options to control deserialization behavior.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="json"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonString<T>(this string json, JsonSerializerOptions? options)
        {
            return JsonSerializer.Deserialize<T>(json, options ?? DefaultOptions)!;
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON file.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="fileName">JSON source path and filename.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="fileName"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonFile<T>(this string fileName)
        {
            return fileName.CreateFromJsonFile<T>(DefaultOptions);
        }

        /// <summary>
        /// Reads (deserializes) an instance of type <typeparamref name="T"/> from a JSON file.
        /// </summary>
        /// <typeparam name="T">Target instance type.</typeparam>
        /// <param name="fileName">JSON source path and filename.</param>
        /// <param name="options">Options to control deserialization behavior.</param>
        /// <returns>A new instance of <typeparamref name="T"/> read from <paramref name="fileName"/>.</returns>
        [return: MaybeNull]
        public static T CreateFromJsonFile<T>(this string fileName, JsonSerializerOptions? options)
        {
            using var fileStream = File.OpenRead(fileName);
            return fileStream.CreateFromJsonPersistentStream<T>(options);
        }

        /// <summary>
        /// Writes (serializes) an instance to a JSON file.
        /// </summary>
        /// <param name="instance">Instance to serialize.</param>
        /// <param name="fileName">Destination path and filename.</param>
        public static void WriteToJsonFile(this object? instance, string fileName)
        {
            instance.WriteToJsonFile(fileName, DefaultOptions);
        }

        /// <summary>
        /// Writes (serializes) an instance to a JSON file.
        /// </summary>
        /// <param name="instance">Instance to serialize.</param>
        /// <param name="fileName">Destination path and filename.</param>
        /// <param name="indented">Whether to format the JSON output with indentation.</param>
        public static void WriteToJsonFile(this object? instance, string fileName, bool indented)
        {
            instance.WriteToJsonFile(fileName, indented ? IndentedOptions : DefaultOptions);
        }

        /// <summary>
        /// Writes (serializes) an instance to a JSON file.
        /// </summary>
        /// <param name="instance">Instance to serialize.</param>
        /// <param name="fileName">Destination path and filename.</param>
        /// <param name="options">Options to control serialization behavior.</param>
        public static void WriteToJsonFile(this object? instance, string fileName, JsonSerializerOptions? options)
        {
            using var fileStream = File.Create(fileName);
            JsonSerializer.Serialize(fileStream, instance, instance?.GetType() ?? typeof(object), options ?? DefaultOptions);
        }

        /// <summary>
        /// Writes (serializes) an instance to a JSON string.
        /// </summary>
        /// <param name="instance">Instance to serialize.</param>
        /// <returns>JSON string representation of <paramref name="instance"/>.</returns>
        public static string WriteToJsonString(this object? instance)
        {
            return instance.WriteToJsonString(DefaultOptions);
        }

        /// <summary>
        /// Writes (serializes) an instance to a JSON string.
        /// </summary>
        /// <param name="instance">Instance to serialize.</param>
        /// <param name="indented">Whether to format the JSON output with indentation.</param>
        /// <returns>JSON string representation of <paramref name="instance"/>.</returns>
        public static string WriteToJsonString(this object? instance, bool indented)
        {
            return instance.WriteToJsonString(indented ? IndentedOptions : DefaultOptions);
        }

        /// <summary>
        /// Writes (serializes) an instance to a JSON string.
        /// </summary>
        /// <param name="instance">Instance to serialize.</param>
        /// <param name="options">Options to control serialization behavior.</param>
        /// <returns>JSON string representation of <paramref name="instance"/>.</returns>
        public static string WriteToJsonString(this object? instance, JsonSerializerOptions? options)
        {
            return JsonSerializer.Serialize(instance, instance?.GetType() ?? typeof(object), options ?? DefaultOptions);
        }
    }
}
