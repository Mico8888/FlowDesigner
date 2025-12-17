using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FlowDesigner.Controls;
using Microsoft.Xaml.Behaviors;

namespace FlowDesigner.Behaviors
{
    /// <summary>
    /// 节点拖拽行为
    /// </summary>
    public class NodeDragBehavior : Behavior<NodeControl>
    {
        private bool _isDragging;
        private Point _dragStartPoint;
        private Point _nodeStartPosition;

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.MouseLeftButtonDown += OnMouseLeftButtonDown;
            AssociatedObject.MouseMove += OnMouseMove;
            AssociatedObject.MouseLeftButtonUp += OnMouseLeftButtonUp;
            AssociatedObject.MouseLeave += OnMouseLeave;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.MouseLeftButtonDown -= OnMouseLeftButtonDown;
            AssociatedObject.MouseMove -= OnMouseMove;
            AssociatedObject.MouseLeftButtonUp -= OnMouseLeftButtonUp;
            AssociatedObject.MouseLeave -= OnMouseLeave;
        }

        private void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (AssociatedObject.NodeData == null) return;

            // 记录拖拽起点和节点初始位置
            _dragStartPoint = e.GetPosition(AssociatedObject.Parent as IInputElement);
            _nodeStartPosition = new Point(AssociatedObject.NodeData.X, AssociatedObject.NodeData.Y);

            // 捕获鼠标确保拖拽事件不丢失
            AssociatedObject.CaptureMouse();
            _isDragging = true;
            e.Handled = true;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging || AssociatedObject.NodeData == null) return;

            // 计算偏移量并更新节点位置
            Point currentPos = e.GetPosition(AssociatedObject.Parent as IInputElement);
            double offsetX = currentPos.X - _dragStartPoint.X;
            double offsetY = currentPos.Y - _dragStartPoint.Y;

            AssociatedObject.NodeData.X = _nodeStartPosition.X + offsetX;
            AssociatedObject.NodeData.Y = _nodeStartPosition.Y + offsetY;
        }

        private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                AssociatedObject.ReleaseMouseCapture();
                e.Handled = true;
            }
        }

        private void OnMouseLeave(object sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                _isDragging = false;
                AssociatedObject.ReleaseMouseCapture();
            }
        }
    }
}