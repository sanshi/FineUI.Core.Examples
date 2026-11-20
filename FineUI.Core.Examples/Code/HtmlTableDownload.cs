using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Mvc;

namespace ExcelExportExamples
{
    internal static class HtmlTableDownload
    {
        public static FileContentResult Create(string table)
        {
            string document = "<!DOCTYPE html><html lang=\"zh-CN\"><head><meta charset=\"utf-8\">"
                + "<title>学生表格</title></head><body>" + table + "</body></html>";
            return new FileContentResult(Encoding.UTF8.GetBytes(document), "text/html; charset=utf-8")
            {
                FileDownloadName = "myexcel.html"
            };
        }
    }

    // 同一响应中的分组图标从示例静态资源读取一次。例如分组 1 读取 res/images/16/1.png，
    // 下载后的 HTML 或 Excel 文件在离线时也能显示图标。
    internal sealed class StudentGroupImages
    {
        private readonly string _directory;
        private readonly Dictionary<int, byte[]> _images = new();

        public StudentGroupImages(string webRoot)
        {
            _directory = Path.Combine(webRoot, "res", "images", "16");
        }

        public byte[] Read(int group)
        {
            if (!_images.TryGetValue(group, out byte[] image))
            {
                image = File.ReadAllBytes(Path.Combine(_directory, group + ".png"));
                _images.Add(group, image);
            }

            return image;
        }

        public string InlineSource(int group) => "data:image/png;base64," + Convert.ToBase64String(Read(group));
    }
}
