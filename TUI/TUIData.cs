using BMOUG2.Core;

namespace BMOUG2.TUI
{
    public class TUIData
    {
        public string PlayerName { get; set; } = string.Empty;
        public string UUID { get; set; } = string.Empty;
        public Dictionary<string, bool> Servers = []; 
        public string StatusMessage
        {
            get;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    field = string.Empty;
                    return;
                }
                string[] input = value.Split('|', StringSplitOptions.RemoveEmptyEntries);
                if (input.Length > 1)
                    field = string.Format(Language.Get(input[0]), input[1..]);
                else
                    field = Language.Get(input[0]);
            }
        } = string.Empty;
        public bool IsTaskRunning { get; set; }
        public int Progress { get; set; }  // 0-100
        public int SelectedIndex { get; set; }  // 列表选中

    }
}
