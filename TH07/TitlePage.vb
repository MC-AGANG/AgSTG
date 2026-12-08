Imports AgSTG
Imports AgSTG.Core
Imports AgSTG.Controls
Imports ResourcePack.TH07
Public Class TitlePage
    Public WithEvents Page As New Page
    Private Group As New GroupBox(430, 232, 160, 120)
    Private WithEvents BT_Start As New Button(0, 0, 160, 24)
    Private WithEvents BT_Extra As New Button(0, 24, 160, 24)
    Private WithEvents BT_Replay As New Button(0, 48, 160, 24)
    Private WithEvents BT_PlayerData As New Button(0, 72, 160, 24)
    Private WithEvents BT_Option As New Button(0, 96, 160, 24)
    Private WithEvents BT_Quit As New Button(0, 120, 160, 24)
    Public MW As MainWindow
    Public Sub Initialize()
        Page.Background = Textures.title_bk
        BT_Start.ForeLayer.Fill = Textures.bt_start(0)
        BT_Start.BackLayer.Fill = Textures.bt_start(1)
        BT_Extra.ForeLayer.Fill = Textures.bt_extra(0)
        BT_Extra.BackLayer.Fill = Textures.bt_extra(1)
        BT_Replay.ForeLayer.Fill = Textures.bt_replay(0)
        BT_Replay.BackLayer.Fill = Textures.bt_replay(1)
        BT_PlayerData.ForeLayer.Fill = Textures.bt_playerdata(0)
        BT_PlayerData.BackLayer.Fill = Textures.bt_playerdata(1)
        BT_Option.ForeLayer.Fill = Textures.bt_option(0)
        BT_Option.BackLayer.Fill = Textures.bt_option(1)
        BT_Quit.ForeLayer.Fill = Textures.bt_quit(0)
        BT_Quit.BackLayer.Fill = Textures.bt_quit(1)
        Page.Controls.Add(Group)
        Group.Buttons.Add(BT_Start)
        Group.Buttons.Add(BT_Extra)
        Group.Buttons.Add(BT_Replay)
        Group.Buttons.Add(BT_PlayerData)
        Group.Buttons.Add(BT_Option)
        Group.Buttons.Add(BT_Quit)
        Group.Opacity = 0
        Page.Act = AddressOf Action
    End Sub
    Public Sub New()
        MyBase.New()
        Initialize()
    End Sub

    Private Sub BT_Start_Clicked() Handles BT_Start.Clicked
        Page.Activated = False
        MW.SP.Page.Activated = True
        Page.Visibility = Visibility.Hidden
        MW.SP.Page.Visibility = Visibility.Visible
        MW.SP.Reset()
    End Sub

    Private Sub BT_Extra_Clicked() Handles BT_Extra.Clicked
        Page.Activated = False
        MW.EP.Page.Activated = True
        Page.Visibility = Visibility.Hidden
        MW.EP.Page.Visibility = Visibility.Visible
        MW.EP.Reset()
    End Sub

    Private Sub BT_Replay_Clicked() Handles BT_Replay.Clicked
        Dim ofd As New Microsoft.Win32.OpenFileDialog With {.Filter = "回放文件 (*.rep)|*.rep", .InitialDirectory = Environment.CurrentDirectory + "\replay"}
        If ofd.ShowDialog() Then
            STG.ReplayMode = True
            STG.Replays.Clear()
            Dim rf As New ReplayFile(ofd.FileName)
            STG.PlayerName = rf.Name
            STG.PlayerID = rf.Character
            For Each r In rf.Stages
                STG.Replays.Add(r)
            Next
            STG.Stages.Clear()
            If rf.Difficulty = Difficulty.Extra Then
                STG.Stages.Add(New StageEx.StageEx(rf.Difficulty))
            Else
                STG.Stages.Add(New Stage1.Stage1(rf.Difficulty))
                STG.Stages.Add(New Stage2.Stage2(rf.Difficulty))
                STG.Stages.Add(New Stage3.Stage3(rf.Difficulty))
                STG.Stages.Add(New Stage4.Stage4(rf.Difficulty))
                STG.Stages.Add(New Stage5.Stage5(rf.Difficulty))
                STG.Stages.Add(New Stage6.Stage6(rf.Difficulty))
            End If
            STG.Difficulty = rf.Difficulty
            STG.Reset()
            MW.GP.PropertyBoard.SetDifficulty(rf.Difficulty)
            Page.Activated = False
            MW.GP.Activated = True
            Page.Visibility = Visibility.Hidden
            MW.GP.Visibility = Visibility.Visible
        End If
    End Sub
    Private Sub BT_Option_Clicked() Handles BT_Option.Clicked
        Page.Activated = False
        MW.OP.Page.Activated = True
        Page.Visibility = Visibility.Hidden
        MW.OP.Page.Visibility = Visibility.Visible
    End Sub
    Private Sub BT_PlayerData_Clicked() Handles BT_PlayerData.Clicked
        Page.Activated = False
        MW.DP.Page.Activated = True
        Page.Visibility = Visibility.Hidden
        MW.DP.Page.Visibility = Visibility.Visible
    End Sub
    Private Sub BT_Quit_Clicked() Handles BT_Quit.Clicked
        MW.Timer1.Stop()
        MW.Close()
    End Sub

    Public Sub Page_ActivatedChanged(Activated As Boolean) Handles Page.ActivatedChanged
        If Activated Then
            ResourcePack.Sounds.PlayMusic(Sounds.mu01)
            STG.ReplayMode = False
            BT_Extra.IsEnabled = False
            For Each rk In STG.ScoreRecord.Results
                If rk.Difficulty <> Difficulty.Extra Then
                    For Each s In rk.Scores
                        If s.Progress = -1 Then
                            BT_Extra.IsEnabled = True
                            Exit For
                        End If
                    Next
                    If BT_Extra.IsEnabled Then
                        Exit For
                    End If
                End If
            Next
        End If
    End Sub
    Private Sub Action()
        Static Tick = 0
        If Tick <= 50 Then
            Group.Opacity = Tick / 50
            Tick += 1
        End If
    End Sub
End Class
