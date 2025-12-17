using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using FlowDesigner.Models;

namespace FlowDesigner.Controls
{
    /// <summary>
    /// 节点控件
    /// </summary>
    public partial class NodeControl : UserControl
    {
        public NodeControl()
        {
            InitializeComponent();
        }

        #region 依赖属性：NodeData
        public NodeData? NodeData
        {
            get => (NodeData?)GetValue(NodeDataProperty);
            set => SetValue(NodeDataProperty, value);
        }

        public static readonly DependencyProperty NodeDataProperty =
            DependencyProperty.Register(nameof(NodeData), typeof(NodeData), typeof(NodeControl),
                new PropertyMetadata(null));
        #endregion
    }

    /// <summary>
    /// 端口类型转可见性转换器
    /// </summary>
    public class PortTypeToVisibilityConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is PortType portType && parameter is string param)
            {
                if ((param == "Input" && portType == PortType.Input) ||
                    (param == "Output" && portType == PortType.Output))
                {
                    return Visibility.Visible;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}