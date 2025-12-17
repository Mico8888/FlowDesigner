using System.Collections.ObjectModel;
using FlowDesigner.Models;

namespace FlowDesigner.Models
{
    /// <summary>
    /// 流程图整体数据模型
    /// </summary>
    public class DiagramData : ObservableObject
    {
        private string _id = Guid.NewGuid().ToString();
        private string _name = "未命名流程图";
        private double _width = 1000.0;
        private double _height = 1500.0;
        private ObservableCollection<NodeData> _nodeDatas = new();
        private ObservableCollection<LinkData> _linkDatas = new();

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

        public ObservableCollection<NodeData> NodeDatas
        {
            get => _nodeDatas;
            set => SetProperty(ref _nodeDatas, value);
        }

        public ObservableCollection<LinkData> LinkDatas
        {
            get => _linkDatas;
            set => SetProperty(ref _linkDatas, value);
        }
    }
}