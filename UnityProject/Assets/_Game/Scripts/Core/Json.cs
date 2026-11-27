using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace Game.Client.Core
{
    /// <summary>JSON settings matching the server: camelCase names, null fields omitted (docs/CONTRACT.md §1).</summary>
    public static class Json
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore,
        };

        public static readonly JsonSerializer Serializer = JsonSerializer.Create(Settings);

        public static string Serialize(object value) => JsonConvert.SerializeObject(value, Settings);

        public static T Deserialize<T>(string json) => JsonConvert.DeserializeObject<T>(json, Settings);

        public static T ToObject<T>(JToken token) => token == null || token.Type == JTokenType.Null ? default : token.ToObject<T>(Serializer);

        public static JToken ToToken(object value) => value == null ? new JObject() : JToken.FromObject(value, Serializer);
    }
}
