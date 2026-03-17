using AnyCAD.Exchange;
using AnyCAD.Foundation;
using AnyCAD.WPF;
using RMTrackerPlan.Manager;
using RMTrackerPlan.Model;
using System;
using System.IO;

using System.Windows.Media;


namespace RMTrackerPlan.Helper
{
    /// <summary>
    /// AnyCAD 常用操作封装类
    /// </summary>
    /// <summary>
    /// AnyCAD Rapid .NET 常用操作封装（完全对齐 anycad.rapid.net.sample 最新示例）
    /// </summary>
    public class AnyCADHelper
    {
        private readonly RenderControl _renderControl;
        private readonly Scene _scene;


        public AnyCADHelper(RenderControl renderControl)
        {
            _renderControl = renderControl ?? throw new ArgumentNullException(nameof(renderControl));
            _scene = renderControl.Scene ?? throw new InvalidOperationException("Scene 未初始化");
          
        }

        //public ObjectModel LoadCADModel(string filePath, bool preferFast = true, bool loadColors = false)
        //{
        //    var nodes = LoadModel(filePath, preferFast, loadColors);
        //    if (nodes != null && nodes.Count > 0)
        //    {
        //        return new ObjectModel(System.IO.Path.GetFileNameWithoutExtension(filePath), nodes);
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException("加载模型失败或未显示任何节点");
        //    }
        //}
        public void SetSelectionFilter(EnumShapeFilter filter)
        {
           
            _renderControl.AddPickFilter(filter);
        }
        public void ClearSelectionFilter()
        {
            _renderControl.ClearPickFilters();
        }

        /// <summary>
        /// 加载模型文件（根据官方指南优化版本）
        /// 1. 快速读取几何数据：ShapeIO.Open + 可选 .brep 缓存（不关心颜色时最快）
        /// 2. 读取模型详细数据：CADReader + 回调（获取颜色、名称等，稍慢）
        /// 3. 通用网格格式：SceneIO.Load（obj/stl/3ds/gltf 等）
        /// </summary>
        /// <param name="filePath">完整路径</param>
        /// <param name="preferFast">优先使用缓存 + 快速 ShapeIO 路径（默认 true）</param>
        /// <param name="loadColors">是否读取颜色/名称等详细信息（使用 CADReader，较慢，默认 false）</param>
        /// <returns>成功显示的 SceneNode 列表（装配体可能多个），失败返回 null 或空列表</returns>
        public List<SceneNode>? LoadModel(string filePath, bool preferFast = true, bool loadColors = false)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            {
                System.Windows.MessageBox.Show($"文件不存在：{filePath}", "提示");
                return null;
            }


            var ext = System.IO.Path.GetExtension(filePath).ToLowerInvariant();
            var nodes = new List<SceneNode>();

            try
            {
                // STEP / IGES 处理（官方重点）
                if (ext is ".stp" or ".step" or ".igs" or ".iges")
                {
                    // 模式2：需要颜色/名称 → 用 CADReader + 回调
                    if (loadColors)
                    {
                        try
                        {
                            var doc = new CADReader();
                            doc.Open(filePath, (xn, shape, trf, color) =>
                            {
                                // 官方示例用法：Transformed(trf) 或 TransformTool.Transform
                                TopoShape transformed;
                                // fallback：如果 Transformed 不存在，用 TransformTool
                                transformed = TransformTool.Transform(shape, trf);
                                var node = _renderControl.ShowShape(transformed, color);
                                if (node != null)
                                    nodes.Add(node);
                            });

                            if (nodes.Count > 0)
                            {
                                _renderControl.ZoomAll();
                            
                                return nodes;
                            }
                            // 如果 CADReader 失败，回退到快速模式
                        }
                        catch (Exception cadEx)
                        {
                            // CADReader 可能不存在或文件不支持，记录日志，回退
                            System.Diagnostics.Debug.WriteLine($"CADReader 失败: {cadEx.Message}");
                        }
                    }

                    // 模式1：快速几何读取（默认或 loadColors=false）
                    TopoShape? shape = null;
                    string brepCache = $"{filePath}.brep";

                    // 优先读缓存（最快）
                    if (preferFast && File.Exists(brepCache))
                    {
                        try
                        {
                            shape = ShapeIO.Open(brepCache);
                        }
                        catch { /* 缓存损坏忽略 */ }
                    }

                    // 无缓存或失败 → 读原始文件
                    if (shape == null)
                    {
                        shape = ShapeIO.Open(filePath);
                        if (shape == null)
                        {
                            System.Windows.MessageBox.Show($"无法读取模型：{System.IO. Path.GetFileName(filePath)}", "错误");
                            return null;
                        }

                        // 异步生成缓存（不阻塞主线程）
                        if (preferFast && !File.Exists(brepCache))
                        {
                            _ = Task.Run(() =>
                            {
                                try { ShapeIO.Save(shape, brepCache); }
                                catch { /* 缓存失败不影响当前加载 */ }
                            });
                        }
                    }

                    // 显示（灰白色）
                    var node = _renderControl.ShowShape(shape, new Vector3(0.8f));
                    if (node != null)
                        nodes.Add(node);

                    _renderControl.ZoomAll();
                
                    return nodes;
                }

                // 网格格式：obj / stl / 3ds / gltf / glb
                else if (ext is ".obj" or ".stl" or ".3ds" or ".gltf" or ".glb")
                {
                    try
                    {
                        // 官方示例：SceneIO.Load + GetMaterialManager
///*                        var matMgr = _renderControl.GetMaterial.IsInitialized; // 确*/保 RenderControl 已初始化
                        var node = SceneIO.Load(filePath);
                        if (node != null)
                        {
                            _renderControl.ShowSceneNode(node);
                            _renderControl.ZoomAll();
                  
                            nodes.Add(node);
                            return nodes;
                        }
                    }
                    catch (Exception meshEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"SceneIO 失败: {meshEx.Message}");
                    }
                }

                // 通用回退：任何格式都尝试 ShapeIO
                var fallbackShape = ShapeIO.Open(filePath);
                if (fallbackShape != null)
                {
                    var node = _renderControl.ShowShape(fallbackShape, new Vector3(0.8f));
                    if (node != null)
                    {
                        nodes.Add(node);
                        _renderControl.ZoomAll();
                  
                        return nodes;
                    }
                }

                System.Windows.MessageBox.Show($"不支持或无法解析的格式：{ext}", "错误");
                return null;
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"加载异常：{ex.Message}", "错误");
                return null;
            }
        }
        public void FitAll()
        {
            _renderControl.ZoomAll();
        }

        public void SetBackground(float r, float g, float b, float a = 1.0f)
        {
            _renderControl.SetBackgroundColor(r, g, b, a);
        }

        public void ClearScene()
        {
            _renderControl.ClearScene();
            _renderControl.ClearAll();
        }

        // 后续可扩展：SetColor、SetTransparency、FitAll 等

        // ... 其他方法 ...

       

        public void FitToNode(SceneNode node)
        {
            if (node == null) return;

            // 聚焦到该节点（视版本不同，可能需要计算包围盒）
           // _renderControl.Scene.(node.GetBoundingBox());
            _renderControl.UpdateLayout();
        }

    }
}