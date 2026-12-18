# Codex + LabVIEW 2019

用自然语言梳理实验要求，用 Windows PowerShell 和 C# 调用 LabVIEW 的 ActiveX 与 VI Scripting。整个流程不需要 Computer Use、鼠标模拟或 MCP 服务。

这个仓库提供一个可以实际运行的加法示例，以及用于已有 VI 的检查和导出脚本。其他题目的生成需要单独编写构建逻辑。

## 快速开始

已实测 Windows x64、英文版 LabVIEW 2019 64 位（19.0）和 Windows PowerShell 5.1。需要完整开发环境、ActiveX Server 和随 LabVIEW 安装的 VI Scripting 示例。只有 Runtime 无法使用。多版本共存时，确认 COM 连接到英文版 19.0。脚本会检查版本和语言。

在仓库根目录运行。先关闭已打开的同名示例，生成过程中避免同时新建其他 VI。

~~~powershell
powershell.exe -NoProfile -File .\scripts\Run.ps1 -Demo
~~~

脚本调用本机 NI 示例 Creating New VI From Scratch.vi，使用加法模式生成 VI，保存到新的时间戳目录，再重新加载并验证数组求和。脚本会启动或连接本机 LabVIEW，不会模拟界面操作。运行成功会打印结果与目录。

~~~text
File=Addition.vi Version=19.0 DiagramBytes=6832 Reload=PASS [3,4] => 7 PASS
~~~

![实际导出的前面板，输出 7](docs/viewp.png)

![实际导出的程序框图](docs/viewd.png)

数组控件只显示首个元素 3，第二个元素 4 可以通过索引查看。框图大小可能随安装环境变化。

生成目录位于 artifacts 下。请一起保留 Addition.vi、ArraySum.vi 和 Example.lvlib。viewp.png 是前面板，viewd.png 是框图，view.html 为原生打印页面，result.txt 保存摘要。

## 检查已有 VI

~~~powershell
powershell.exe -NoProfile -File .\scripts\Run.ps1 -VI "D:\Lab\Test.vi"
~~~

只对可信的本地 VI 使用。此模式检查当前编辑状态、框图大小与执行状态，调用 PrintVIToHTML 导出画面，比较前后文件内容。它不会调用目标 VI 的 Run 或 Save。加载 VI 本身可能触发其依赖或打开时的行为。仅凭可加载和可编辑无法确认运算结果或硬件采集有效。

## 把工作流用于课程实验

1. 以题目、教材和视频最终画面为依据，分别写清前面板、程序框图和预期输出。记录画面时间点，标记相互矛盾的要求。
2. 从原生模板或空白 VI 开始，用 VI Scripting 创建结构、节点和连线。优先复用已验证的辅助 VI。保留原件，所有修改放进新目录。
3. 用强类型 COM 接口设置输入、运行并读取结果。循环程序测试 Stop，文件程序测试读写与关闭，采集程序区分仿真和实机。
4. 保存并关闭引用，重新加载后复测。导出前面板和框图，逐项比较控件文字、坐标范围、数据类型和接线。
5. 只把失败摘要、必要的代码片段和两张导出图交给 Codex。保留本地原始日志，避免反复读取长视频和完整 XML。

可直接复制 [Codex 任务模板](examples/task.md)。生成示例的源码见 [Workflow.cs](scripts/Workflow.cs)，COM 接口见 [Interop.cs](scripts/Interop.cs)。本仓库不包含课程原片、整套作业、NI 安装文件或第三方辅助库。

## 常见问题

- 找不到示例时，检查 LabVIEW 安装目录下的 examples/Application Control/VI Scripting/Creating VIs。
- 连接错误时，核对 Tools → Options → VI Server 的 ActiveX 设置，以及 LabVIEW 和 PowerShell 的权限级别。
- 某些弹窗会阻塞 COM。关闭相应弹窗后，在新的 PowerShell 进程重试。
- 使用中文控件时先导出试验图检查编码。不同系统的代码页可能不同。
