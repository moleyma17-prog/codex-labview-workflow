using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;

[ComImport,Guid("9a872072-0a06-11d1-90b7-00a024ce2744"),InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface ILVApplication2019 {
 [DispId(2)] string Version {get;}
 [DispId(25)] string ApplicationDirectory {get;}
 [DispId(99)] string Language {get;}
 [DispId(8)] object ExportedVIs {get;}
 [DispId(14)] bool PrintSetupCustomPanel {get;set;}
 [DispId(15)] bool PrintSetupCustomControls {get;set;}
 [DispId(19)] bool PrintSetupCustomDiagram {get;set;}
 [DispId(2041)] string GetVIVersion(string path,out uint version);
 [DispId(2004)] [return:MarshalAs(UnmanagedType.IDispatch)] object GetVIReference(string path,string password,bool reserve,int options);
}
[ComImport,Guid("9a872074-0a06-11d1-90b7-00a024ce2744"),InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface ILVVI2019 {
 [DispId(558)] bool EditMode {get;set;}
 [DispId(1061)] void CloseFrontPanel();
 [DispId(1006)] void PrintVIToHTML(string path,bool append,int format,int imageFormat,int imageDepth,string imageDirectory);
 [DispId(543)] int BDSize {get;}
 [DispId(557)] int ExecState {get;}
 [DispId(1002)] void SaveInstrument(string file,bool copy,bool withoutDiagram);
 [DispId(1011)] void MakeCurValueDefault();
 [DispId(1013)] object GetControlValue(string name);
 [DispId(1014)] void SetControlValue(string name,object value);
 [DispId(1017)] void Run(bool async);
}
[ComImport,Guid("9a872072-0a06-11d1-90b7-00a024ce2744"),InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface IAdditionApp {
 [DispId(2086)] [return:MarshalAs(UnmanagedType.IDispatch)] object CreateLibrary(bool createPalette);
}
[ComImport,Guid("0033443a-0a06-11d1-90b7-00a024ce2744"),InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface IAdditionLibrary {
 [DispId(901068836)] [return:MarshalAs(UnmanagedType.IDispatch)] object AddItemFromMemory(string name);
 [DispId(1292952584)] void Save(string path);
}
[ComImport,Guid("000d6d4f-0a06-11d1-90b7-00a024ce2744"),InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
public interface IAdditionProjectItem {
 [DispId(901069831)] object VI { [return:MarshalAs(UnmanagedType.IDispatch)] get; }
}
