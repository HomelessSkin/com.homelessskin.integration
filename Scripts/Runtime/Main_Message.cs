using UI;

using UnityEngine;

namespace Integration
{
    public class Main_Message : ChatMessage
    {
        [Space]
        [SerializeField] MenuButton DeleteButton;
        [SerializeField] MenuButton TimeoutButton;
        [SerializeField] MenuButton BanButton;

        public override void Init(ChatMessageData data)
        {
            base.Init(data);

            DeleteButton.AddInput("Delete Message Button", data.MessageID);
            TimeoutButton.AddInput("Timeout Button", data.UserID);
            BanButton.AddInput("Ban Button", data.UserID);
        }
    }
}