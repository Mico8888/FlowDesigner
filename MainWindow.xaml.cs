using System.Windows;
using System.Windows.Input;
using FlowDesigner.Controls;
using FlowDesigner.Models;
using FlowDesigner.Services;
using Microsoft.Win32;

namespace FlowDesigner
{
    /// <summary>
    /// 主窗口
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly FlowService _flowService = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 新建节点按钮点击
        /// </summary>
        private void NewNode_Click(object sender, RoutedEventArgs e)
        {
            AddNewNode("新节点", 200, 200);
        }

        /// <summary>
        /// 从节点库添加节点到画布
        /// </summary>
        private void NodeLibraryItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement elem && elem.DataContext is string nodeName)
            {
                // 获取鼠标在窗口中的位置
                Point mousePos = e.GetPosition(this);
                // 在鼠标位置创建节点
                AddNewNode(nodeName, mousePos.X - 80, mousePos.Y - 50);
            }
        }

        /// <summary>
        /// 添加新节点到画布
        /// </summary>
        private void AddNewNode(string nodeName, double x, double y)
        {
            var node = new NodeData
            {
                Name = nodeName,
                X = x,
                Y = y
            };

            // 添加输入端口
            node.Ports.Add(new PortData
            {
                PortType = PortType.Input,
                Name = "输入",
                Dock = "Left"
            });

            // 添加输出端口
            node.Ports.Add(new PortData
            {
                PortType = PortType.Output,
                Name = "输出",
                Dock = "Right"
            });

            diagramCanvas.DiagramData.NodeDatas.Add(node);
        }

        /// <summary>
        /// 执行流程
        /// </summary>
        private async void ExecuteFlow_Click(object sender, RoutedEventArgs e)
        {
            await _flowService.ExecuteFlow(diagramCanvas.DiagramData);
        }

        /// <summary>
        /// 保存流程
        /// </summary>
        private void SaveFlow_Click(object sender, RoutedEventArgs e)
        {
            var sfd = new SaveFileDialog
            {
                Filter = "流程图文件 (*.json)|*.json|所有文件 (*.*)|*.*",
                DefaultExt = "json",
                FileName = $"流程图_{DateTime.Now:yyyyMMddHHmmss}",
                Title = "保存流程图"
            };

            if (sfd.ShowDialog() == true)
            {
                _flowService.SaveFlow(diagramCanvas.DiagramData, sfd.FileName);
            }
        }

        /// <summary>
        /// 加载流程
        /// </summary>
        private void LoadFlow_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "流程图文件 (*.json)|*.json|所有文件 (*.*)|*.*",
                Title = "加载流程图"
            };

            if (ofd.ShowDialog() == true)
            {
                var diagramData = _flowService.LoadFlow(ofd.FileName);
                if (diagramData != null)
                {
                    diagramCanvas.DiagramData = diagramData;
                }
            }
        }

        /// <summary>
        /// 清空画布
        /// </summary>
        private void ClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("确定清空所有节点和连线吗？", "确认",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                diagramCanvas.DiagramData = new DiagramData();
            }
        }
    }
}