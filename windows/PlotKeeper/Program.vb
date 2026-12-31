' PlotKeeper - Small Cemetery Records
' Copyright (c) 2026 Brett Bensley and Mark Bensley.
' See TERMS.txt: provided "as is", no warranty.
Option Strict On
Option Explicit On

Imports System
Imports System.IO
Imports System.Windows.Forms

Namespace PlotKeeper

    ' Entry point.
    '   PlotKeeper.exe                 real records (see .cfg below)
    '   PlotKeeper.exe demo            fictional demo records
    '   PlotKeeper.exe C:\path\file.db open that database
    '   PlotKeeper.exe --seed-demo <path>   write demo db, exit
    '   PlotKeeper.exe --create-clean <path> write clean db, exit
    ' Settings: plain PlotKeeper.cfg beside the exe (database=...).
    ' There is no .exe.config. With no cfg entry: plotkeeper.db
    ' beside the program if present, else
    ' %AppData%\PlotKeeper\plotkeeper.db, created clean (empty).
    Public Module Program

        <STAThread>
        Public Sub Main(args As String())
            If args.Length >= 2 AndAlso
               (args(0) = "--seed-demo" OrElse
                args(0) = "--create-clean") Then
                Try
                    If File.Exists(args(1)) Then File.Delete(args(1))
                    Dim db As New Db(args(1),
                                     AddressOf Provider.CreateConnection)
                    Dim err = If(args(0) = "--seed-demo",
                                 db.SeedDemo(), "")
                    Environment.ExitCode = If(err = "", 0, 1)
                Catch
                    Environment.ExitCode = 1
                End Try
                Return
            End If
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.Run(New FMain(args))
        End Sub

        Public Function BaseDir() As String
            Return AppDomain.CurrentDomain.BaseDirectory
        End Function

        Public Function ConfigPath() As String
            Return Path.Combine(BaseDir(), "PlotKeeper.cfg")
        End Function

        Public Function ConfiguredDbPath() As String
            Try
                If File.Exists(ConfigPath()) Then
                    Dim cfg = Logic.ParseConfig(
                        File.ReadAllText(ConfigPath()))
                    Dim p As String = Nothing
                    If cfg.TryGetValue("database", p) AndAlso
                       p.Trim() <> "" Then
                        If Path.IsPathRooted(p.Trim()) Then
                            Return p.Trim()
                        End If
                        Return Path.Combine(BaseDir(), p.Trim())
                    End If
                End If
            Catch
                ' A damaged .cfg never stops the program opening.
            End Try
            Return ""
        End Function

        Public Sub SaveConfiguredDbPath(path As String)
            Try
                File.WriteAllText(ConfigPath(), Logic.ConfigText(path))
            Catch
                ' Read-only folder: the program still works; the
                ' choice simply is not remembered.
            End Try
        End Sub

        Public Function DefaultDbPath() As String
            Dim configured = ConfiguredDbPath()
            If configured <> "" Then Return configured
            Dim beside = Path.Combine(BaseDir(), "plotkeeper.db")
            If File.Exists(beside) Then Return beside
            Return Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "PlotKeeper", "plotkeeper.db")
        End Function

        Public Function DemoDbPath() As String
            Return Path.Combine(BaseDir(), "plotkeeper-demo.db")
        End Function

    End Module

End Namespace
