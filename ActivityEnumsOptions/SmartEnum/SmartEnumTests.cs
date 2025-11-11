using System.Text.Json;
using System.Text.Json.Serialization;

namespace ActivityEnumsOptions.SmartEnum;


public class ChannelIdsJsonConverter : JsonConverter<ChannelIds>
{
    public override ChannelIds Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? value = reader.GetString() ?? throw new JsonException("ChannelIds value cannot be null");
        return ChannelIds.FromValue(value);
    }

    public override void Write(Utf8JsonWriter writer, ChannelIds value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}

public abstract class ChannelIds
{
    public static readonly ChannelIds MsTeams = new MsTeamsChannelId();
    public static readonly ChannelIds WebChat = new WebChatChannelId();
    public static readonly ChannelIds BizChat = new BizChatChannelId();
    public abstract string Value { get; }
    private sealed class MsTeamsChannelId : ChannelIds
    {
        public override string Value => "msteams";
    }
    private sealed class WebChatChannelId : ChannelIds
    {
        public override string Value => "webchat";
    }
    private sealed class BizChatChannelId : ChannelIds
    {
        public override string Value => "bizchat";
    }

    public static ChannelIds FromValue(string value)
    {
        return value switch
        {
            "msteams" => MsTeams,
            "webchat" => WebChat,
            "bizchat" => BizChat,
            _ => throw new ArgumentException($"Unknown channel ID: {value}")
        };
    }
}


public class ActivityTypesJsonConverter : JsonConverter<ActivityTypes>
{
    public override ActivityTypes Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? value = reader.GetString() ?? throw new JsonException("ActivityTypes value cannot be null");
        return ActivityTypes.FromValue(value);
    }

    public override void Write(Utf8JsonWriter writer, ActivityTypes value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.Value);
    }
}

public abstract class ActivityTypes
{
    public static readonly ActivityTypes Message = new MessageActivityType();
    public static readonly ActivityTypes Event = new EventActivityType();
    public static readonly ActivityTypes ConversationUpdate = new ConversationUpdateActivityType();
    public static readonly ActivityTypes Invoke = new InvokeActivityType();
    public abstract string Value { get; }
    private sealed class MessageActivityType : ActivityTypes
    {
        public override string Value => "message";
    }
    private sealed class EventActivityType : ActivityTypes
    {
        public override string Value => "event";
    }
    private sealed class ConversationUpdateActivityType : ActivityTypes
    {
        public override string Value => "conversationUpdate";
    }
    private sealed class InvokeActivityType : ActivityTypes
    {
        public override string Value => "invoke";
    }

    public static ActivityTypes FromValue(string value)
    {
        return value switch
        {
            "message" => Message,
            "event" => Event,
            "conversationUpdate" => ConversationUpdate,
            "invoke" => Invoke,
            _ => throw new ArgumentException($"Unknown activity type: {value}")
        };
    }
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
        Type = ActivityTypes.Message,
        ChannelId = ChannelIds.MsTeams,
        Id = Guid.NewGuid().ToString(),
        Text = text
    };

    public string ToJsonString() =>
        JsonSerializer.Serialize(this, s_jsonSerializerOptions);
    public static AnActivityDefinition? FromJsonString(string json) =>
        JsonSerializer.Deserialize<AnActivityDefinition>(json, s_jsonSerializerOptions);
}


public class SmartEnumTests
{
    [Fact]
    public void TestActivityDefinitionCreation()
    {
        AnActivityDefinition activity = AnActivityDefinition.CreateMessageActivity("Hello, World!");
        Assert.Equal(ActivityTypes.Message, activity.Type);
        Assert.Equal(ChannelIds.MsTeams, activity.ChannelId);
        Assert.Equal("Hello, World!", activity.Text);
        Assert.False(string.IsNullOrEmpty(activity.Id));

        Assert.True(activity.Type == ActivityTypes.Message);
        Assert.True(activity.ChannelId == ChannelIds.MsTeams);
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
        Assert.Equal(ChannelIds.MsTeams, activity.ChannelId);
        Assert.Equal("12345", activity.Id);
        Assert.Equal(ActivityTypes.Message, activity.Type);
        Assert.Equal("Hello!", activity.Text);
    }
}
