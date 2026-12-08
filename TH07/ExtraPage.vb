Imports AgSTG
Imports AgSTG.Core
Imports AgSTG.Controls
Imports ResourcePack.TH07

Public Class ExtraPage
    Public WithEvents Page As New Page
    Private GB_Difficulty As New GroupBox(192, 96, 256, 480)
    Private GB_Character As New GroupBox(0, 0, 640, 480)
    Private LB_Title As New Label(192, 16, 256, 64)
    Private WithEvents BT_Extra As New Button(0, 100, 256, 96)
    Private WithEvents BT_Player0 As New Button(0, 0, 640, 480)
    Private WithEvents BT_Player1 As New Button(0, 0, 640, 480)
    Public MW As MainWindow
    Private difficulty As Difficulty
    Private State As Boolean = False
    Public Sub Initialize()
        Page.Background = Textures.select_background
        LB_Title.BackLayer.Fill = Textures.title_difficulty
        BT_Extra.ForeLayer.Fill = Textures.sl_extra
        BT_Extra.BackLayer.Fill = Textures.sl_extra_b
        Page.Controls.Add(GB_Difficulty)
        Page.Controls.Add(LB_Title)
        GB_Difficulty.Buttons.Add(BT_Extra)

        BT_Player0.BackLayer.Fill = Textures.sl_pl0
        BT_Player1.BackLayer.Fill = Textures.sl_pl1
        GB_Character.Buttons.Add(BT_Player0)
        GB_Character.Buttons.Add(BT_Player1)
        GB_Character.IsEnabled = False
        GB_Character.Visibility = Visibility.Hidden
        GB_Character.Direction = GroupDirection.Both
        Page.Controls.Add(GB_Character)
        BT_Player0.Visibility = Visibility.Visible
        BT_Player1.Visibility = Visibility.Hidden
        Page.Act = AddressOf Action
    End Sub

    Public Sub New()
        MyBase.New()
        Initialize()
    End Sub

    Private Sub BT_Easy_Clicked() Handles BT_Extra.Clicked
        SetDifficulty(Difficulty.Extra)
    End Sub

    Private Sub BT_Player0_Clicked() Handles BT_Player0.Clicked
        STG.ReplayMode = False
        STG.Stages.Clear()
        STG.Stages.Add(New StageEx.StageEx(difficulty))
        STG.Difficulty = difficulty
        STG.PlayerID = 0
        MW.GP.Activated = True
        Page.Visibility = Visibility.Hidden
        Page.Activated = False
        MW.GP.Visibility = Visibility.Visible
        STG.Reset()
        MW.GP.PropertyBoard.SetDifficulty(difficulty)
    End Sub

    Private Sub BT_Player1_Clicked() Handles BT_Player1.Clicked
        STG.ReplayMode = False
        STG.Stages.Clear()
        STG.Stages.Add(New StageEx.StageEx(difficulty))
        STG.Difficulty = difficulty
        STG.PlayerID = 1
        MW.GP.Activated = True
        Page.Visibility = Visibility.Hidden
        Page.Activated = False
        MW.GP.Visibility = Visibility.Visible
        STG.Reset()
        MW.GP.PropertyBoard.SetDifficulty(difficulty)
    End Sub

    Private Sub BT_Player0_SelectionChanged(sender As Object, Selected As Boolean) Handles BT_Player0.SelectionChanged
        BT_Player0.Visibility = Visibility.Visible
        BT_Player1.Visibility = Visibility.Hidden
        Page.FreezeTime = 15
    End Sub

    Private Sub BT_Player1_SelectionChanged(sender As Object, Selected As Boolean) Handles BT_Player1.SelectionChanged
        BT_Player0.Visibility = Visibility.Hidden
        BT_Player1.Visibility = Visibility.Visible
        Page.FreezeTime = 15
    End Sub

    Private Sub SetDifficulty(value As Difficulty)
        KeyState.Shoot = False
        Page.FreezeTime = 15
        difficulty = value
        LB_Title.BackLayer.Fill = Textures.title_character
        State = True
        GB_Difficulty.IsEnabled = False
        GB_Difficulty.Visibility = Visibility.Hidden
        GB_Character.IsEnabled = True
        GB_Character.Visibility = Visibility.Visible
        If BT_Player0.IsEnabled = False Then
            GB_Character.SelectedIndex = 1
            BT_Player1.Selected = True
            BT_Player0.Selected = False
            BT_Player0.Visibility = Visibility.Hidden
            BT_Player1.Visibility = Visibility.Visible
        End If
    End Sub
    Public Sub Reset()
        State = False
        GB_Character.IsEnabled = False
        GB_Character.Visibility = Visibility.Hidden
        GB_Difficulty.IsEnabled = True
        GB_Difficulty.Visibility = Visibility.Visible
        LB_Title.BackLayer.Fill = Textures.title_difficulty
        Page.FreezeTime = 15

    End Sub
    Public Sub Page_ActivatedChanged(Activated As Boolean) Handles Page.ActivatedChanged
        If Activated Then
            Page.FreezeTime = 15
            BT_Player0.IsEnabled = False
            BT_Player1.IsEnabled = False
            For Each rk In STG.ScoreRecord.Results
                If rk.Difficulty <> Difficulty.Extra AndAlso rk.Character = PlayerType.灵梦 Then
                    For Each s In rk.Scores
                        If s.Progress = -1 Then
                            BT_Player0.IsEnabled = True
                            Exit For
                        End If
                    Next
                    If BT_Player0.IsEnabled Then Exit For
                End If
            Next
            For Each rk In STG.ScoreRecord.Results
                If rk.Difficulty <> Difficulty.Extra AndAlso rk.Character = PlayerType.魔理沙 Then
                    For Each s In rk.Scores
                        If s.Progress = -1 Then
                            BT_Player1.IsEnabled = True
                            Exit For
                        End If
                    Next
                    If BT_Player1.IsEnabled Then Exit For
                End If
            Next
        End If
    End Sub
    Private Sub Action()
        If KeyState.Bomb OrElse KeyState.Escape Then
            If State = True Then
                Reset()
            Else
                Page.Visibility = Visibility.Hidden
                Page.Activated = False
                MW.TP.Page.Activated = True
                MW.TP.Page.Visibility = Visibility.Visible
            End If
            ResourcePack.Sounds.PlaySound(ResourcePack.Sounds.cancel00)
        End If
    End Sub
End Class
