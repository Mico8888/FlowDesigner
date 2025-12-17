using System.IO;
using System.Windows;
using FlowDesigner.Models;
using Newtonsoft.Json;

namespace FlowDesigner.Services
{
    /// <summary>
    /// 流程图业务服务
    /// </summary>
    public class FlowService
    {
        /// <summary>
        /// 执行流程图（拓扑排序执行节点）
        /// </summary>
        public async Task ExecuteFlow(DiagramData diagramData)
        {
            if (diagramData == null || !diagramData.NodeDatas.Any())
            {
                MessageBox.Show("无节点可执行", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // 拓扑排序获取执行顺序
                var executionOrder = TopologicalSort(diagramData);

                // 按顺序执行每个节点
                foreach (var node in executionOrder)
                {
                    node.State = NodeState.Running;
                    node.Message = "执行中...";

                    // 收集上游节点输出作为当前节点输入
                    CollectInputParameters(diagramData, node);

                    // 异步执行节点
                    await Task.Run(node.Execute);
                }

                MessageBox.Show("流程执行完成！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show($"执行失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"执行异常：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 拓扑排序（解决节点执行依赖）
        /// </summary>
        private List<NodeData> TopologicalSort(DiagramData diagramData)
        {
            var result = new List<NodeData>();
            var visited = new HashSet<string>();
            var tempVisited = new HashSet<string>();

            foreach (var node in diagramData.NodeDatas)
            {
                if (!visited.Contains(node.ID))
                {
                    VisitNode(node, diagramData, visited, tempVisited, result);
                }
            }

            return result;
        }

        /// <summary>
        /// 递归访问节点构建执行顺序
        /// </summary>
        private void VisitNode(NodeData node, DiagramData diagramData,
                              HashSet<string> visited, HashSet<string> tempVisited, List<NodeData> result)
        {
            // 检测循环引用
            if (tempVisited.Contains(node.ID))
                throw new InvalidOperationException($"流程图存在循环引用：{node.Name}");

            if (!visited.Contains(node.ID))
            {
                tempVisited.Add(node.ID);

                // 先执行所有依赖的前置节点
                var dependentLinks = diagramData.LinkDatas.Where(l => l.ToNodeID == node.ID);
                foreach (var link in dependentLinks)
                {
                    var prevNode = diagramData.NodeDatas.FirstOrDefault(n => n.ID == link.FromNodeID);
                    if (prevNode != null)
                    {
                        VisitNode(prevNode, diagramData, visited, tempVisited, result);
                    }
                }

                tempVisited.Remove(node.ID);
                visited.Add(node.ID);
                result.Add(node);
            }
        }

        /// <summary>
        /// 收集上游节点输出作为当前节点输入参数
        /// </summary>
        private void CollectInputParameters(DiagramData diagramData, NodeData node)
        {
            var inputLinks = diagramData.LinkDatas.Where(l => l.ToNodeID == node.ID);
            foreach (var link in inputLinks)
            {
                var sourceNode = diagramData.NodeDatas.FirstOrDefault(n => n.ID == link.FromNodeID);
                if (sourceNode != null)
                {
                    // 合并上游输出参数
                    foreach (var output in sourceNode.Outputs)
                    {
                        if (!node.Parameters.ContainsKey(output.Key))
                        {
                            node.Parameters[output.Key] = output.Value;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 保存流程图到JSON文件
        /// </summary>
        public void SaveFlow(DiagramData diagramData, string filePath)
        {
            try
            {
                var settings = new JsonSerializerSettings
                {
                    Formatting = Formatting.Indented,
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    TypeNameHandling = TypeNameHandling.Auto
                };

                string json = JsonConvert.SerializeObject(diagramData, settings);
                File.WriteAllText(filePath, json);

                MessageBox.Show("流程图保存成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 从JSON文件加载流程图
        /// </summary>
        public DiagramData? LoadFlow(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("文件不存在！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }

                string json = File.ReadAllText(filePath);
                var settings = new JsonSerializerSettings
                {
                    ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                    TypeNameHandling = TypeNameHandling.Auto
                };

                var diagramData = JsonConvert.DeserializeObject<DiagramData>(json, settings);
                MessageBox.Show("流程图加载成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
                return diagramData;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return null;
            }
        }
    }
}