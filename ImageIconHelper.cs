using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace JNLOS
{
    public static class ImageIconHelper
    {
        // 扫描窗口中的Image控件并修复图标引用
        public static void FixWindowIcons(Window w)
        {
            try
            {
                if (w == null) return;
                
                // 遍历逻辑树
                foreach (var child in LogicalTreeHelper.GetChildren(w))
                {
                    TryFixElement(child);
                }
            }
            catch { }
        }

        private static void TryFixElement(object element)
        {
            if (element is Image img)
            {
                try
                {
                    // 处理XAML图标文件
                    if (img.Source == null && img.Tag is string tag && tag.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase))
                    {
                        string xamlPath = tag;
                        if (File.Exists(xamlPath))
                        {
                            // 加载XAML DrawingImage
                            using (var stream = File.OpenRead(xamlPath))
                            {
                                var drawingImage = (DrawingImage)System.Windows.Markup.XamlReader.Load(stream);
                                img.Source = drawingImage;
                            }
                        }
                    }
                    // 处理其他图标格式
                    else if (img.Source is BitmapImage bi && bi.UriSource != null)
                    {
                        string sourcePath = bi.UriSource.OriginalString;
                        if (sourcePath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
                        {
                            // SVG转PNG回退
                            string svgPath = sourcePath.TrimStart('/','\\');
                            string pngPath = Path.ChangeExtension(svgPath, ".png");
                            if (File.Exists(pngPath))
                            {
                                img.Source = new BitmapImage(new Uri(Path.GetFullPath(pngPath), UriKind.Absolute));
                            }
                            else
                            {
                                img.Source = CreatePlaceholderImage();
                            }
                        }
                    }
                }
                catch { }
            }

            if (element is DependencyObject dob)
            {
                foreach (var child in LogicalTreeHelper.GetChildren(dob))
                {
                    TryFixElement(child);
                }
            }
        }

        private static ImageSource CreatePlaceholderImage()
        {
            try
            {
                var drawingGroup = new DrawingGroup();
                var background = new GeometryDrawing(new SolidColorBrush(Color.FromRgb(0x00,0x78,0xD7)), null, new RectangleGeometry(new Rect(0,0,64,64)));
                drawingGroup.Children.Add(background);
                var formatted = new FormattedText("JN", System.Globalization.CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"), 24, Brushes.White, 1.0);
                var text = new GeometryDrawing(Brushes.White, null, formatted.BuildGeometry(new Point(8,16)));
                drawingGroup.Children.Add(text);
                return new DrawingImage(drawingGroup);
            }
            catch
            {
                return null!;
            }
        }
        
        // 新的方法：直接加载XAML图标
        public static ImageSource LoadXamlIcon(string xamlPath)
        {
            try
            {
                if (File.Exists(xamlPath))
                {
                    using (var stream = File.OpenRead(xamlPath))
                    {
                        return (ImageSource)System.Windows.Markup.XamlReader.Load(stream);
                    }
                }
            }
            catch { }
            
            return CreatePlaceholderImage();
        }
    }
}