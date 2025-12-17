using System.Windows.Media;
using FlowDesigner.Models;

namespace FlowDesigner.Models
{
    /// <summary>
    /// 端口类型
    /// </summary>
    public enum PortType { Input, Output }

    /// <summary>
    /// 端口数据模型
    /// </summary>
    public class PortData : ObservableObject
    {
        private string _id = Guid.NewGuid().ToString();
        private string _nodeId = string.Empty;
        private PortType _portType;
        private string _name = string.Empty;
        private double _width = 6.0;
        private double _height = 6.0;
        private string _dock = string.Empty;
        private Brush _fill = Brushes.White;
        private double _strokeThickness = 1.0;

        public string ID
        {
            get => _id;
            set => SetProperty(ref _id, value);
        }

        public string NodeID
        {
            get => _nodeId;
            set => SetProperty(ref _nodeId, value);
        }

        public PortType PortType
        {
            get => _portType;
            set => SetProperty(ref _portType, value);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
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

        public string Dock
        {
            get => _dock;
            set => SetProperty(ref _dock, value);
        }

        public Brush Fill
        {
            get => _fill;
            set => SetProperty(ref _fill, value);
        }

        public double StrokeThickness
        {
            get => _strokeThickness;
            set => SetProperty(ref _strokeThickness, value);
        }
    }
}