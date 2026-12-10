using Core;

using TMPro;

using UnityEngine;

namespace Integration
{
    public abstract class ChatMessage : MonoBehaviour
    {
        [SerializeField] TMP_Text Nick;
        [SerializeField] TMP_Text Badges;
        [SerializeField] TMP_Text Content;

        protected ChatMessageData Data;

        public virtual void Init(ChatMessageData data)
        {
            Data = data;

            if (data.Badges != null)
            {
                var badges = "";
                for (int b = 0; b < data.Badges.Count; b++)
                    badges += $"<sprite name=\"{StreamingSprites.Asset}_{data.Badges[b]}\">";

                Badges.text = badges;
            }

            Nick.text = $"{data.Agent}";
            Content.text = $"{data.Message}";
        }

        public ChatMessageData GetData() => Data;
    }
}