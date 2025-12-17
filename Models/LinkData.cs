using FlowDesigner.Models;

namespace FlowDesigner.Models
{
    /// <summary>
    /// 节点状态
    /// </summary>
    public enum NodeState { Wait, Running, Completed, Error }

    /// <summary>
    /// 连线数据模型
    /// </summary>
    public class LinkData : ObservableObject
    {
        private string _id = Guid.NewGuid().ToString();
        private string _name = "连线";
        private string _fromNodeID = string.Empty;
        private string _toNodeID = string.Empty;
        private string _fromPortID = string.Empty;
        private string _toPortID = string.Empty;
        private NodeState _state = NodeState.Wait;
        private double _fontSize = 12.0;
        private string _stroke = "#FFFFA500";

        public string ID
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string FromNodeID
        {
            get => _fromNodeID;
            set => SetProperty(ref _fromNodeID, value);
        }

        public string ToNodeID
        {
            get => _toNodeID;
            set => SetProperty(ref _toNodeID, value);
        }

        public string FromPortID
        {
            get => _fromPortID;
            set => SetProperty(ref _fromPortID, value);
        }

        public string ToPortID
        {
            get => _toPortID;
            set => SetProperty(ref _toPortID, value);
        }

        public NodeState State
        {
            get => _state;
            set => SetProperty(ref _state, value);
        }

        public double FontSize
        {
            get => _fontSize;
            set => SetProperty(ref _fontSize, value);
        }

        public string Stroke
        {
            get => _stroke;
            set => SetProperty(ref _stroke, value);
        }
    }
}