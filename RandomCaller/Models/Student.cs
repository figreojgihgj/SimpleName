namespace RandomCaller.Models;

public class Student
{
    /// <summary>
    /// 学号（排序依据）
    /// </summary>
    public string StudentId { get; set; } = string.Empty;

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 班级（可选）
    /// </summary>
    public string Class { get; set; } = string.Empty;
}