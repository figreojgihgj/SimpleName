using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RandomCaller.Helpers;
using RandomCaller.Models;
using Microsoft.UI.Dispatching;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Threading.Tasks;

namespace RandomCaller.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly Random _random = new();
    private List<Student> _allStudents = new();
    // 改为可空，通过属性赋值
    private DispatcherQueue? _dispatcherQueue;

    // 【关键修复】添加公共无参构造函数（XAML 必须）
    public MainViewModel() { }

    // 保留带参数的构造函数（代码中手动创建时使用）
    public MainViewModel(DispatcherQueue dispatcherQueue)
    {
        _dispatcherQueue = dispatcherQueue;
    }

    // 【新增】供 XAML 构造后设置 DispatcherQueue 的属性
    public DispatcherQueue DispatcherQueue
    {
        set => _dispatcherQueue = value;
    }

    /// <summary>
    /// 已选中的学生
    /// </summary>
    [ObservableProperty]
    private Student? _selectedStudent;

    /// <summary>
    /// 学生列表（用于显示）
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Student> _students = new();

    /// <summary>
    /// 状态信息（如已加载数量、提示等）
    /// </summary>
    [ObservableProperty]
    private string _statusMessage = "请选择 CSV 文件加载名单";

    /// <summary>
    /// 随机点名命令
    /// </summary>
    public ICommand CallRandomStudentCommand => new RelayCommand(CallRandomStudent);

    /// <summary>
    /// 加载 CSV 文件命令
    /// </summary>
    public ICommand LoadCsvFileCommand => new RelayCommand<string>(LoadCsvFile);

    /// <summary>
    /// 加载 CSV 文件并更新学生列表
    /// </summary>
    private void LoadCsvFile(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        try
        {
            _allStudents = CsvHelper.ReadStudentsFromCsv(filePath);
            Students.Clear();
            _allStudents.ForEach(Students.Add);

            StatusMessage = $"已加载 {_allStudents.Count} 名学生（按学号排序）";
            SelectedStudent = null;
        }
        catch (Exception ex)
        {
            StatusMessage = $"加载失败：{ex.Message}";
        }
    }

    /// <summary>
    /// 随机抽取学生（带动画效果逻辑）
    /// </summary>
    private void CallRandomStudent()
    {
        // 验证 DispatcherQueue 已设置
        if (_dispatcherQueue == null)
        {
            StatusMessage = "初始化失败：缺少 DispatcherQueue";
            return;
        }

        if (_allStudents.Count == 0)
        {
            StatusMessage = "请先加载学生名单！";
            return;
        }

        // 模拟滚动动画（快速切换多个学生后停止）
        StatusMessage = "正在随机抽取...";
        SelectedStudent = null;

        // 使用 Task 模拟动画效果
        _ = Task.Run(async () =>
        {
            // 快速切换 20 个随机学生（每 50ms 一次）
            for (int i = 0; i < 20; i++)
            {
                var randomIndex = _random.Next(_allStudents.Count);
                _dispatcherQueue.TryEnqueue(() =>
                {
                    SelectedStudent = _allStudents[randomIndex];
                });
                await Task.Delay(50);
            }

            // 最终选中一个学生
            var finalIndex = _random.Next(_allStudents.Count);
            _dispatcherQueue.TryEnqueue(() =>
            {
                SelectedStudent = _allStudents[finalIndex];
                StatusMessage = $"恭喜！抽到 {SelectedStudent?.Name}（学号：{SelectedStudent?.StudentId}）";
            });
        });
    }
}