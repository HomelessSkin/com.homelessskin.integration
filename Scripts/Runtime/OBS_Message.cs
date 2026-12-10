using UnityEngine;
using UnityEngine.UI;

namespace Integration
{
    public class OBS_Message : ChatMessage
    {
        [Space]
        [SerializeField] Image Icon;

        public override void Init(ChatMessageData data)
        {
            base.Init(data);

            //Icon.gameObject.SetActive(input.Point == 1);
        }
    }
}