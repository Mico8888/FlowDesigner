using FlowDesigner.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace FlowDesigner.Controls
{
    /// <summary>
    /// 连线控件
    /// </summary>
    public partial class LinkControl : UserControl
    {
        public LinkControl()
        {
            InitializeComponent();
            DataContext = this;

            // 监听数据变化自动更新连线
            PropertyChangedEventManager.AddHandler(this, OnLinkDataChanged, nameof(LinkData));
            PropertyChangedEventManager.AddHandler(this, OnNodesChanged, nameof(Nodes));
        }

        /// <summary>
        /// 更新连线坐标
        /// </summary>
        private void UpdateLinkPoints()
        {
            if (LinkData == null || Nodes == null) return;

            // 查找起始和目标节点
            var fromNode = Nodes.FirstOrDefault(n => n.ID == LinkData.FromNodeID);
            var toNode = Nodes.FirstOrDefault(n => n.ID == LinkData.ToNodeID);

            if (fromNode == null || toNode == null) return;

            // 计算连线起点（输出节点右侧中间）
            StartPoint = new Point(
                fromNode.X + fromNode.Width,
                fromNode.Y + fromNode.Height / 2);

            // 计算连线终点（输入节点左侧中间）
            EndPoint = new Point(
                toNode.X,
                toNode.Y + toNode.Height / 2);

            // 贝塞尔曲线控制点
            Point1 = new Point(StartPoint.X + 50, StartPoint.Y);
            Point2 = new Point(EndPoint.X - 50, EndPoint.Y);

            // 文字位置（连线中间）
            TextPosition = new Point(
                (StartPoint.X + EndPoint.X) / 2 - 20,
                (StartPoint.Y + EndPoint.Y) / 2 - 10);
        }

        private void OnLinkDataChanged(object? sender, EventArgs e) => UpdateLinkPoints();
        private void OnNodesChanged(object? sender, EventArgs e)
        {
            UpdateLinkPoints();
            // 监听节点位置变化
            if (Nodes != null)
            {
                foreach (var node in Nodes)
                {
                    PropertyChangedEventManager.AddHandler(node, (s, _) => UpdateLinkPoints(), nameof(node.X));
                    PropertyChangedEventManager.AddHandler(node, (s, _) => UpdateLinkPoints(), nameof(node.Y));
                }
            }
        }

        #region 依赖属性
        public LinkData? LinkData
        {
            get => (LinkData?)GetValue(LinkDataProperty);
            set => SetValue(LinkDataProperty, value);
        }

        public static readonly DependencyProperty LinkDataProperty =
            DependencyProperty.Register(nameof(LinkData), typeof(LinkData), typeof(LinkControl),
                new PropertyMetadata(null));

        public ObservableCollection<NodeData>? Nodes
        {
            get => (ObservableCollection<NodeData>?)GetValue(NodesProperty);
            set => SetValue(NodesProperty, value);
        }

        public static readonly DependencyProperty NodesProperty =
            DependencyProperty.Register(nameof(Nodes), typeof(ObservableCollection<NodeData>), typeof(LinkControl),
                new PropertyMetadata(null));
        #endregion

        #region 连线坐标属性
        public Point StartPoint { get; set; }
        public Point Point1 { get; set; }
        public Point Point2 { get; set; }
        public Point EndPoint { get; set; }
        public Point TextPosition { get; set; }
        #endregion
    }
}