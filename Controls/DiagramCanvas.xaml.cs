using FlowDesigner.Models;
using System.Windows;
using System.Windows.Controls;

namespace FlowDesigner.Controls
{
    /// <summary>
    /// 流程图画布控件
    /// </summary>
    public partial class DiagramCanvas : UserControl
    {
        public DiagramCanvas()
        {
            InitializeComponent();
            DiagramData = new DiagramData();
        }

        #region 依赖属性：DiagramData
        public DiagramData DiagramData
        {
            get => (DiagramData)GetValue(DiagramDataProperty);
            set => SetValue(DiagramDataProperty, value);
        }

        public static readonly DependencyProperty DiagramDataProperty =
            DependencyProperty.Register(nameof(DiagramData), typeof(DiagramData), typeof(DiagramCanvas),
                new PropertyMetadata(null));
        #endregion
    }
}