using System.Collections.Generic;

using Input;

using UI;

using UnityEngine;

namespace Integration
{
    public class Messenger : MonoBehaviour
    {
        [SerializeField] Scroll Scroll;
        [SerializeField] GameObject MessagePrefab;

        void Start()
        {
            Scroll.Init(MessagePrefab);
        }

        public void ClearChat()
        {
            var view = Scroll.GetView();
            for (int m = 0; m < view.Count; m++)
                Scroll.ToPool(m);
        }

        protected virtual bool FromPool(out RectTransform t) => Scroll.TryGetFromPool(out t);
        public void OnMessage(ChatMessageData data)
        {
            if (FromPool(out var m))
            {
                m.GetComponent<ChatMessage>().Init(data);

                Scroll.ToView(m);
            }
        }

        #region OUTER INPUT
        public void OnDeleteMessage(StructedInput input)
        {
            var data = input.Unpack<ChatMessageData>();

            var view = Scroll.GetView();
            for (int v = 0; v < view.Count; v++)
            {
                var transform = view[v];
                var message = transform.GetComponent<ChatMessage>();
                var m_Data = message.GetData();
                if (m_Data.Source == data.Source &&
                      m_Data.MessageID == data.MessageID)
                {
                    Scroll.ToPool(v);

                    break;
                }
            }
        }
        public void OnBan(StructedInput input)
        {
            var ban = input.Unpack<BanViewer>();

            var toRemove = new List<int>();
            var view = Scroll.GetView();
            for (int m = 0; m < view.Count; m++)
            {
                var transform = view[m];
                var message = transform.GetComponent<ChatMessage>();
                var m_Input = message.GetData();
                if (m_Input.Source == ban.Source &&
                      m_Input.UserID == ban.UserID)
                {
                    //StreamingSprites.RemoveRange(message.GetSmiles());

                    toRemove.Add(m);
                }
            }

            for (int t = toRemove.Count - 1; t >= 0; t--)
                Scroll.ToPool(toRemove[t]);
        }
        #endregion
    }
}