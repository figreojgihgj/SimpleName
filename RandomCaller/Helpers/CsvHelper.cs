using RandomCaller.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace RandomCaller.Helpers;

public static class CsvHelper
{
    /// <summary>
    /// 从 CSV 文件读取学生名单（按学号升序排序）
    /// </summary>
    /// <param name="filePath">CSV 文件路径</param>
    /// <returns>排序后的学生列表</returns>
    public static List<Student> ReadStudentsFromCsv(string filePath)
    {
        var students = new List<Student>();

        if (!File.Exists(filePath))
            return students;

        // 读取所有行（跳过表头）
        var lines = File.ReadAllLines(filePath, Encoding.UTF8)
            .Skip(1)
            .Where(line => !string.IsNullOrWhiteSpace(line));

        foreach (var line in lines)
        {
            var parts = line.Split(',');
            if (parts.Length >= 2) // 至少包含学号和姓名
            {
                students.Add(new Student
                {
                    StudentId = parts[0].Trim(),
                    Name = parts[1].Trim(),
                    Class = parts.Length >= 3 ? parts[2].Trim() : string.Empty
                });
            }
        }

        // 按学号升序排序
        return students.OrderBy(s => s.StudentId).ToList();
    }
}