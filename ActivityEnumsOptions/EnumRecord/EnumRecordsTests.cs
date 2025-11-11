using System.Text.Json;
using System.Text.Json.Serialization;

namespace ActivityEnumsOptions.EnumRecord
{

    public class ChannelIdsJsonConverter : JsonConverter<ChannelIds>
    {
        public override ChannelIds Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? value = reader.GetString();
            return value switch
            {
                "msteams" => new ChannelIds.MsTeams(),
                "webchat" => new ChannelIds.WebChat(),
                "bizchat" => new ChannelIds.BizChat(),
                _ => throw new JsonException($"Unknown channel ID value: {value}")
            };
        }

        public override void Write(Utf8JsonWriter writer, ChannelIds value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Value);
        }
    }

    public abstract record ChannelIds(string Value)
    {
        public sealed record MsTeams() : ChannelIds("msteams");
        public sealed record WebChat() : ChannelIds("webchat");
        public sealed record BizChat() : ChannelIds("bizchat");
    }

    public class ActivityTypesJsonConverter : JsonConverter<ActivityTypes>
    {
        public override ActivityTypes Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string? value = reader.GetString();
            return value switch
            {
                "message" => new ActivityTypes.Message(),
                "conversationUpdate" => new ActivityTypes.ConversationUpdate(),
                "event" => new ActivityTypes.ActivityEvent(),
                "invoke" => new ActivityTypes.Invoke(),
                "invokeResponse" => new ActivityTypes.InvokeResponse(),
                "typing" => new ActivityTypes.Typing(),
                "deleteUserData" => new ActivityTypes.DeleteUserData(),
                "contactRelationUpdate" => new ActivityTypes.ContactRelationUpdate(),
                "installationUpdate" => new ActivityTypes.InstallationUpdate(),
                "messageReaction" => new ActivityTypes.MessageReaction(),
                _ => throw new JsonException($"Unknown ActivityTypes value: {value}")
            };
        }

        public override void Write(Utf8JsonWriter writer, ActivityTypes value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.Value);
        }
    }


    public abstract record ActivityTypes(string Value)
    {
        public sealed record Message() : ActivityTypes("message");
        public sealed record ConversationUpdate() : ActivityTypes("conversationUpdate");
        public sealed record ActivityEvent() : ActivityTypes("event");
        public sealed record Invoke() : ActivityTypes("invoke");
        public sealed record InvokeResponse() : ActivityTypes("invokeResponse");
        public sealed record Typing() : ActivityTypes("typing");
        public sealed record DeleteUserData() : ActivityTypes("deleteUserData");
        public sealed record ContactRelationUpdate() : ActivityTypes("contactRelationUpdate");
        public sealed record InstallationUpdate() : ActivityTypes("installationUpdate");
        public sealed record MessageReaction() : ActivityTypes("messageReaction");
    }

    public class AnActivityDefinition
    {
        private static readonly JsonSerializerOptions s_jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        [JsonConverter(typeof(ChannelIdsJsonConverter))]
        public ChannelIds? ChannelId { get; set; }
        public string? Id { get; set; }
        [JsonConverter(typeof(ActivityTypesJsonConverter))]
        public ActivityTypes? Type { get; set; }
        public string? Text { get; set; }

        public static AnActivityDefinition CreateMessageActivity(string text) => new()
        {
            Type = new ActivityTypes.Message(),
            ChannelId = new ChannelIds.MsTeams(),
            Id = Guid.NewGuid().ToString(),
            Text = text
        };

        public string ToJsonString() =>
            JsonSerializer.Serialize(this, s_jsonSerializerOptions);
        public static AnActivityDefinition? FromJsonString(string json) =>
            JsonSerializer.Deserialize<AnActivityDefinition>(json, s_jsonSerializerOptions);
    }


    public class EnumRecordsTests
    {
        [Fact]
        public void TestActivityDefinitionCreation()
        {
            AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Hello, World!");
            Assert.IsType<ActivityTypes.Message>(activity.Type);
            Assert.IsType<ChannelIds.MsTeams>(activity.ChannelId);
            Assert.Equal("Hello, World!", activity.Text);
            Assert.False(string.IsNullOrEmpty(activity.Id));
        }

        [Fact]
        public void TestActivityDefinitionUpdate()
        {
            AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Initial Text");
            activity.Text = "Updated Text";
            Assert.Equal("Updated Text", activity.Text);
        }

        [Fact]
        public void TestSerialization()
        {
            AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Serialize Me");
            string json = activity.ToJsonString();
            AnActivityDefinition? deserializedActivity = AnActivityDefinition.FromJsonString(json);
            Assert.NotNull(deserializedActivity);
            Assert.Equal(activity.Type, deserializedActivity.Type);
            Assert.Equal(activity.ChannelId, deserializedActivity.ChannelId);
            Assert.Equal(activity.Text, deserializedActivity.Text);
            Assert.Equal(activity.Id, deserializedActivity.Id);
        }

        [Fact]
        public void TestDeserialization()
        {
            string json = """
            {
                "channelId":"msteams",
                "id":"12345",
                "type":"message",
                "text":"Hello!"
            }
            """;
            AnActivityDefinition? activity = AnActivityDefinition.FromJsonString(json);
            Assert.NotNull(activity);
            Assert.IsType<ChannelIds.MsTeams>(activity.ChannelId);
            Assert.Equal("12345", activity.Id);
            Assert.IsType<ActivityTypes.Message>(activity.Type);
            Assert.Equal("Hello!", activity.Text);
        }
    }
}
