using System.Text.Json;
using System.Text.Json.Serialization;
using Raccoon.Extensions.OpenTelemetry.DemoConsumerApi.Models;

namespace Raccoon.Extensions.OpenTelemetry.DemoConsumerApi.Clients;

/// <summary>
/// Source-generated JSON metadata for every request and response type on <see cref="IDemoApiClient"/>.
/// Generated Refit clients serialize only the types a context describes, so a type added to the
/// interface must be listed here too. Web defaults give camelCase names and case-insensitive reads.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ServerInfoResponse))]
[JsonSerializable(typeof(HttpBinResponse))]
[JsonSerializable(typeof(VersionResponse))]
[JsonSerializable(typeof(WatchedMovieResponse))]
[JsonSerializable(typeof(List<WatchedMovieResponse>))]
[JsonSerializable(typeof(CosmosContainerResponse))]
public partial class DemoApiJsonContext : JsonSerializerContext;
