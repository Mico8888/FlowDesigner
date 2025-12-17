using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using FlowDesigner.Controls;
using FlowDesigner.Models;
using Microsoft.Xaml.Behaviors;

namespace FlowDesigner.Behaviors
{
    /// <summary>
    /// 节点连线行为
    /// </summary>
    public class NodeLinkBehavior : Behavior<NodeControl>
    {
        private bool _isLinking;
        private LinkData _tempLink = new();
        private Canvas? _canvas;
        private Path? _tempPath;
        private Point _startPoint;

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.MouseRightButtonDown += OnMouseRightButtonDown;
            AssociatedObject.MouseMove += OnMouseMove;
            AssociatedObject.MouseRightButtonUp += OnMouseRightButtonUp;

            // 获取父级画布
            _canvas = FindParent<Canvas>(AssociatedObject);
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.MouseRightButtonDown -= OnMouseRightButtonDown;
            AssociatedObject.MouseMove -= OnMouseMove;
            AssociatedObject.MouseRightButtonUp -= OnMouseRightButtonUp;
        }

        private void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (AssociatedObject.NodeData == null || _canvas == null) return;

            // 仅从输出端口开始连线
            var outputPort = AssociatedObject.NodeData.Ports.FirstOrDefault(p => p.PortType == PortType.Output);
            if (outputPort == null) return;

            // 记录起点
            _startPoint = e.GetPosition(_canvas);

            // 初始化临时连线
            _tempLink = new LinkData
            {
                FromNodeID = AssociatedObject.NodeData.ID,
                FromPortID = outputPort.ID
            };

            // 创建临时可视化连线
            _tempPath = new Path
            {
                Stroke = (Brush)new BrushConverter().ConvertFromString(_tempLink.Stroke)!,
                StrokeThickness = 2,
                Data = new PathGeometry
                {
                    Figures = new PathFigureCollection
                    {
                        new PathFigure(_startPoint, new PathSegmentCollection
                        {
                            new BezierSegment(_startPoint, _startPoint, _startPoint, true)
                        }, false)
                    }
                }
            };

            _canvas.Children.Add(_tempPath);
            _isLinking = true;
            e.Handled = true;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isLinking || _tempPath == null || _canvas == null) return;

            // 实时更新临时连线位置
            Point currentPoint = e.GetPosition(_canvas);
            var geometry = (PathGeometry)_tempPath.Data;
            var segment = (BezierSegment)geometry.Figures[0].Segments[0];

            segment.Point1 = new Point(_startPoint.X + 50, _startPoint.Y);
            segment.Point2 = new Point(currentPoint.X - 50, currentPoint.Y);
            segment.Point3 = currentPoint;
        }

        private void OnMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isLinking || _tempPath == null || _canvas == null || _tempLink == null) return;

            // 移除临时连线
            _canvas.Children.Remove(_tempPath);

            // 检测是否连接到目标节点
            Point endPoint = e.GetPosition(_canvas);
            var hitResult = VisualTreeHelper.HitTest(_canvas, endPoint);

            if (hitResult?.VisualHit is FrameworkElement hitElement)
            {
                // 查找目标节点控件
                var targetNode = FindParent<NodeControl>(hitElement);
                if (targetNode != null && targetNode != AssociatedObject)
                {
                    // 仅连接到输入端口
                    var inputPort = targetNode.NodeData?.Ports.FirstOrDefault(p => p.PortType == PortType.Input);
                    if (inputPort != null)
                    {
                        // 完成连线创建
                        _tempLink.ToNodeID = targetNode.NodeData!.ID;
                        _tempLink.ToPortID = inputPort.ID;

                        // 添加到流程图数据
                        var diagramCanvas = FindParent<DiagramCanvas>(_canvas);
                        diagramCanvas?.DiagramData.LinkDatas.Add(_tempLink);
                    }
                }
            }

            // 重置状态
            _isLinking = false;
            _tempLink = new LinkData();
            _tempPath = null;
            e.Handled = true;
        }

        /// <summary>
        /// 向上查找指定类型的父元素
        /// </summary>
        private T? FindParent<T>(DependencyObject child) where T : DependencyObject
        {
            if (child == null) return null;

            DependencyObject? parent = VisualTreeHelper.GetParent(child);
            if (parent is T typedParent)
                return typedParent;

            return FindParent<T>(parent);
        }
    }
}