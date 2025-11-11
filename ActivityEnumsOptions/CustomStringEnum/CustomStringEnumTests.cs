using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static ActivityEnumsOptions.CustomStringEnum.StringEnum;

namespace ActivityEnumsOptions.CustomStringEnum
{
    public class ChannelIds(string value) : StringEnum(value)
    {
        public static readonly ChannelIds MsTeams = new("msteams");
        public bool IsMsTeams => MsTeams.Equals(Value);
        public static readonly ChannelIds WebChat = new("webchat");
        public bool IsWebChat => WebChat.Equals(Value);
        public static readonly ChannelIds BizChat = new("bizchat");
        public bool IsBizChat => BizChat.Equals(Value);
    }

    public class ActivityTypes(string value) : StringEnum(value)
    {
        public static readonly ActivityTypes Message = new("message");
        public bool IsMessage => Message.Equals(Value);
        public static readonly ActivityTypes ConversationUpdate = new("conversationUpdate");
        public bool IsConversationUpdate => ConversationUpdate.Equals(Value);
        public static readonly ActivityTypes Event = new("event");
        public bool IsEvent => Event.Equals(Value);
        public static readonly ActivityTypes Invoke = new("invoke");
        public bool IsInvoke => Invoke.Equals(Value);
        public static readonly ActivityTypes InvokeResponse = new("invokeResponse");
        public bool IsInvokeResponse => InvokeResponse.Equals(Value);
        public static readonly ActivityTypes Typing = new("typing");
        public bool IsTyping => Typing.Equals(Value);
        public static readonly ActivityTypes DeleteUserData = new("deleteUserData");
        public bool IsDeleteUserData => DeleteUserData.Equals(Value);
        public static readonly ActivityTypes ContactRelationUpdate = new("contactRelationUpdate");
        public bool IsContactRelationUpdate => ContactRelationUpdate.Equals(Value);
        public static readonly ActivityTypes InstallationUpdate = new("installationUpdate");
        public bool IsInstallationUpdate => InstallationUpdate.Equals(Value);
        public static readonly ActivityTypes MessageReaction = new("messageReaction");
        public bool IsMessageReaction => MessageReaction.Equals(Value);
    }

    public class AnActivityDefinition
    {
        private static readonly JsonSerializerOptions s_jsonSerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        [JsonConverter(typeof(StringEnumJsonConverter<ChannelIds>))]
        public ChannelIds? ChannelId { get; set; }
        public string? Id { get; set; }
        [JsonConverter(typeof(StringEnumJsonConverter<ActivityTypes>))]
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
    public class CustomStringEnumTests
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
            Assert.Equal(activity.Type!, deserializedActivity.Type!.Value);
            Assert.Equal(activity.ChannelId!, deserializedActivity.ChannelId!.Value);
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
            Assert.Equal(ChannelIds.MsTeams, activity.ChannelId!.Value);
            Assert.Equal("12345", activity.Id);
            Assert.Equal(ActivityTypes.Message, activity.Type!.Value);
            Assert.Equal("Hello!", activity.Text);
        }
    }
}
