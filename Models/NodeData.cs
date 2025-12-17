using System.Collections.ObjectModel;
using FlowDesigner.Models;

namespace FlowDesigner.Models
{
    /// <summary>
    /// 节点数据模型
    /// </summary>
    public class NodeData : ObservableObject
    {
        private string _id = Guid.NewGuid().ToString();
        private string _name = "新节点";
        private double _x;
        private double _y;
        private double _width = 120.0;
        private double _height = 35.0;
        private string _icon = string.Empty;
        private NodeState _state = NodeState.Wait;
        private string _message = string.Empty;
        private ObservableCollection<PortData> _ports = new();
        private Dictionary<string, object> _parameters = new();
        private Dictionary<string, object> _outputs = new();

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

        public double X
        {
            get => _x;
            set => SetProperty(ref _x, value);
        }

        public double Y
        {
            get => _y;
            set => SetProperty(ref _y, value);
        }

        public double Width
        {
            get => _width;
            set => SetProperty(ref _width, value);
        }

        public double Height
        {
            get => _height;
            set => SetProperty(ref _height, value);
        }

        public string Icon
        {
            get => _icon;
            set => SetProperty(ref _icon, value);
        }

        public NodeState State
        {
            get => _state;
            set => SetProperty(ref _state, value);
        }

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ObservableCollection<PortData> Ports
        {
            get => _ports;
            set => SetProperty(ref _ports, value);
        }

        public Dictionary<string, object> Parameters
        {
            get => _parameters;
            set => SetProperty(ref _parameters, value);
        }

        public Dictionary<string, object> Outputs
        {
            get => _outputs;
            set => SetProperty(ref _outputs, value);
        }

        /// <summary>
        /// 节点执行方法
        /// </summary>
        public virtual void Execute()
        {
            State = NodeState.Running;
            // 模拟执行耗时
            Thread.Sleep(1000);

            // 模拟输出参数
            Outputs["Result"] = $"{Name} 执行结果：{DateTime.Now:HH:mm:ss}";
            Outputs["NodeID"] = ID;

            State = NodeState.Completed;
            Message = "执行成功";
        }
    }
}