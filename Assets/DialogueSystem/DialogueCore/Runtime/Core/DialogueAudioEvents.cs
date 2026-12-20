using System;

namespace Runtime.Dialogue.Core
{
    /// <summary>
    /// 入力や分岐 UI などから Audio 層を直接参照せずに SE 再生を要求するためのイベントハブ。
    /// </summary>
    public static class DialogueAudioEvents
    {
        public static event Action<string> OnPlaySERequested;

        public static void RequestPlaySE(string seKey)
        {
            if (string.IsNullOrEmpty(seKey)) return;
            OnPlaySERequested?.Invoke(seKey);
        }
    }
}
