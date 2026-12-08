Imports System.Numerics
Imports ResourcePack
Imports AgSTG.Core
''' <summary>
''' 表示游戏事件发生的区域
''' </summary>
Public Class STG
    ''' <summary>
    ''' 游戏内所有实体的集合
    ''' </summary>
    Public Shared Objects As New List(Of GameObject)
    ''' <summary>
    ''' 需要移除的对象
    ''' 里面的内容将在一帧的末尾被清理
    ''' </summary>
    Public Shared Objects_rm As New List(Of GameObject)
    ''' <summary>
    ''' 在穷举对象过程中需要添加对象时请先将对象添加到此处
    ''' </summary>
    Public Shared Objects_Add As New List(Of GameObject)
    ''' <summary>
    ''' 可视化渲染的区域
    ''' </summary>
    Public Shared MainBoard As Canvas
    ''' <summary>
    ''' 自机
    ''' </summary>
    Public Shared WithEvents Player As Player
    ''' <summary>
    ''' 获取或设置玩家机体编号
    ''' </summary>
    Public Shared PlayerID As Integer
    ''' <summary>
    ''' 获取或设置历史最高分数
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property HiScore As Long
    ''' <summary>
    ''' 获取或设置当前分数
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property Score As Long
    ''' <summary>
    ''' 获取或设置当前残机数量
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property Life As Byte = 2
    ''' <summary>
    ''' 获取或设置当前残机碎片数量
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property LifePiece As Byte
    ''' <summary>
    ''' 获取或设置当前符卡数量
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property Spell As Byte = 3
    ''' <summary>
    ''' 获取或设置当前符卡碎片数量
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property SpellPiece As Byte
    ''' <summary>
    ''' 获取或设置当前火力
    ''' </summary>
    Public Shared Property Power As Short = 100
    ''' <summary>
    ''' 获取或设置当前最大得点
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property PointValue As Long = 10000
    ''' <summary>
    ''' 获取或设置当前擦弹数量
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property Graze As Long
    ''' <summary>
    ''' 获取或设置视角摇晃还会持续多久
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property ShakeFrame As Integer
    ''' <summary>
    ''' 获取或设置是否处于Boss战状态
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property BossAttack As Boolean
    ''' <summary>
    ''' 获取或设置是否处于回放状态
    ''' </summary>
    ''' <returns></returns>
    Public Shared Property ReplayMode As Boolean
    Public Shared PlayerName As String
    Public Shared Replays As New List(Of Replay)
    ''' <summary>
    ''' 获取或设置当前难度
    ''' </summary>
    Public Shared Difficulty As Difficulty
    ''' <summary>
    ''' 获取或设置当前关卡列表
    ''' </summary>
    Public Shared Stages As New List(Of Stage)
    ''' <summary>
    ''' 获取或设置是否使用了续关
    ''' </summary>
    Public Shared Continued As Boolean = False
    Public Shared CurrentStage As Integer = 0
    Public Shared BackLayer As Grid
    Public Shared BackLayer_BlackHole As wpfpslib.BlackHoleEffect
    Public Shared timerarea As NumberLabel
    Public Shared SpellCardLabel As CardLabel
    Public Shared bonusfail As Boolean = False
    Public Shared WithEvents DialogArea As DialogArea
    Public Shared TitleArea As Rectangle
    Public Shared MusicArea As Label
    Public Shared NameArea As BossName
    Public Shared Event GameClear()
    Public Shared Event GameOver()
    Public Shared Blur As Effects.BlurEffect
    Private Shared _CurrentStage As Stage = Nothing
    Private Shared NoBulletTick As Integer = 0
    Public Shared ScoreRecord As ScoreFile
    Public Shared MissFrame As Integer = 0
    Private Shared RC_inv As Rectangle
    Private Shared EG_inv(5) As EllipseGeometry
    Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs)
        Height = 448
        Width = 384
        NL_Time.Textures = Textures.number(0)
    End Sub
    Public Sub New()
        InitializeComponent()
        MainBoard = mb
        BackLayer = BL
        BackLayer_BlackHole = BL_BH
        timerarea = NL_Time

        SpellCardLabel = SA
        DialogArea = DA
        TitleArea = RC_Title
        MusicArea = LB_Music
        NameArea = BN
        Blur = Me_Blur
        RC_inv = RC_Invert
        EG_inv(0) = EG_Invert0
        EG_inv(1) = EG_Invert1
        EG_inv(2) = EG_Invert2
        EG_inv(3) = EG_Invert3
        EG_inv(4) = EG_Invert4
        EG_inv(5) = EG_Invert5
    End Sub
    Public Sub Render()
        If Stages.Count > 0 Then
            If Not ReplayMode Then
                Replays.Last.KeyData.Add(KeyState.Encode)
            Else
                KeyState.Decode(Replays(CurrentStage).KeyData(Stages(CurrentStage).Ticks))
            End If
        End If
        For Each obj In Objects
            obj.Ticks += 1
            obj.Render()
            obj.Move()
        Next
        If NoBulletTick > 0 Then
            For Each obj In Objects_Add
                Objects.Add(obj)
                If obj.ObjectType = ObjectType.Bullet Then
                    CType(obj, Bullet).BreakCountDown = 8
                    CType(obj, Bullet).Act = Nothing
                End If
            Next
            NoBulletTick -= 1
        Else
            For Each obj In Objects_Add
                Objects.Add(obj)
            Next
        End If
        Objects_Add.Clear()
        For Each obj In Objects_rm
            Objects.Remove(obj)
        Next
        Objects_rm.Clear()
        SpellCardLabel.Render()
        If ShakeFrame > 0 Then
            Shake()
        End If
        DialogArea.Render()
        If Stages.Count > 0 Then
            If CurrentStage >= 0 Then
                Stages(CurrentStage).Render()
            End If
        End If
        NameArea.Render()
        If MissFrame > 0 Then
            RenderMissFrame()
        End If
    End Sub
    Public Shared Sub ClearBullet()
        Dim temp As Bullet
        For Each obj In Objects
            If obj.ObjectType = ObjectType.Bullet Then
                temp = obj
                If temp.Breakable Then
                    temp.BreakCountDown = temp.GetDistance(Player) \ 16
                    temp.Act = Nothing
                End If
            End If
        Next
        NoBulletTick = 8
    End Sub
    ''' <summary>
    ''' 获取所有符合tag要求的子弹
    ''' </summary>
    ''' <param name="Tag"></param>
    ''' <returns></returns>
    Public Shared Function SearchEnemy(Tag As Object) As List(Of Enemy)
        Dim output As New List(Of Enemy)
        For Each obj In Objects
            If obj.ObjectType = ObjectType.Enemy AndAlso obj.Tag IsNot Nothing AndAlso obj.Tag.Equals(Tag) Then
                output.Add(obj)
            End If
        Next
        Return output
    End Function
    ''' <summary>
    ''' 获取所有敌机
    ''' </summary>
    ''' <returns></returns>
    Public Shared Function SearchEnemy() As List(Of Enemy)
        Dim output As New List(Of Enemy)
        For Each obj In Objects
            If obj.ObjectType = ObjectType.Enemy Then
                output.Add(obj)
            End If
        Next
        Return output
    End Function
    Public Shared Function SearchBullet(Tag As Object) As List(Of Bullet)
        Dim output As New List(Of Bullet)
        For Each obj In Objects
            If obj.ObjectType = ObjectType.Bullet AndAlso obj.Tag IsNot Nothing AndAlso obj.Tag.Equals(Tag) Then
                output.Add(obj)
            End If
        Next
        Return output
    End Function
    ''' <summary>
    ''' 获取所有子弹
    ''' </summary>
    ''' <returns></returns>
    Public Shared Function SearchBullet() As List(Of Bullet)
        Dim output As New List(Of Bullet)
        For Each obj In Objects
            If obj.ObjectType = ObjectType.Bullet Then
                output.Add(obj)
            End If
        Next
        Return output
    End Function
    ''' <summary>
    ''' 重置STG
    ''' </summary>
    Public Shared Sub Reset()
        If _CurrentStage IsNot Nothing AndAlso _CurrentStage.Background IsNot Nothing AndAlso BackLayer.Children.Contains(_CurrentStage.Background) Then
            _CurrentStage.Reset()
            _CurrentStage = Nothing
        End If
        BackLayer_BlackHole.Radius = 0
        If Stages.Count > 0 AndAlso Stages.Count > CurrentStage Then
            Stages(CurrentStage).Unload()
        End If
        For Each s In Stages
            s.Reset()
        Next
        CurrentStage = -1
        If Not IsNothing(ScoreRecord) Then
            For Each rk In ScoreRecord.Results
                If rk.Character = PlayerID AndAlso rk.Difficulty = Difficulty Then
                    HiScore = rk.Scores(0).Score
                    Exit For
                End If
            Next
        End If
        Score = 0
        Life = 2
        LifePiece = 0
        Spell = 3
        SpellPiece = 0
        Graze = 0
        Select Case Difficulty
            Case Difficulty.Easy
                PointValue = 5000
            Case Difficulty.Normal
                PointValue = 10000
            Case Difficulty.Hard
                PointValue = 15000
            Case Difficulty.Lunatic
                PointValue = 20000
            Case Difficulty.Extra
                PointValue = 25000
        End Select
        Power = 100
        If Not ReplayMode Then
            Replays.Clear()
        End If
        If Stages.Count > 0 Then
            NextStage()
        End If
        For Each e In Objects
            MainBoard.Children.Remove(e)
        Next
        For Each e In Objects_Add
            MainBoard.Children.Remove(e)
        Next
        Objects.Clear()
        Objects_Add.Clear()
        Objects_rm.Clear()
        Select Case PlayerID
            Case 0
                Player = New Player.Player0
            Case 1
                Player = New Player.Player1
        End Select
        Objects.Add(Player)
        AddHandler Player.GameOver, AddressOf Player_GameOver
        Continued = False
        DialogArea.Hide()
        SpellCardLabel.Visibility = Visibility.Hidden
        timerarea.Visibility = Visibility.Hidden
        NameArea.Visibility = Visibility.Hidden
        RC_inv.Visibility = Visibility.Hidden
    End Sub
    ''' <summary>
    ''' 更新符卡计时器
    ''' </summary>
    ''' <param name="Value">倒计时剩余时间</param>
    Public Shared Sub UpdateTime(Value As Integer)
        If Value >= 6000 Then
            timerarea.Update("99.99")
        ElseIf Value < 0 Then
            timerarea.Update("0.00")
        Else
            If Value Mod 60 = 0 Then
                If Value <= 180 Then
                    Sounds.PlaySound(Sounds.timeout, 0.8)
                ElseIf Value <= 540 Then
                    Sounds.PlaySound(Sounds.timeout2, 0.8)
                End If
            End If
            If Value <= 540 Then
                timerarea.Textures = Textures.number(2)
            Else
                timerarea.Textures = Textures.number(0)
            End If
            timerarea.Update((Value / 60).ToString("00.00"))
        End If
    End Sub
    Private Sub Shake()
        ShakeFrame -= 1
        If ShakeFrame = 0 Then
            me_translate.X = 0
            me_translate.Y = 0
        Else
            me_translate.X = ShakeFrame * Rnd() - ShakeFrame / 2
            me_translate.Y = ShakeFrame * Rnd() - ShakeFrame / 2
        End If
    End Sub
    ''' <summary>
    ''' 进入下一关
    ''' </summary>
    Public Shared Sub NextStage()
        If Not IsNothing(Sounds.CurrentMusic) Then
            Sounds.StopSound(Sounds.CurrentMusic)
            Sounds.CurrentMusic = -1
        End If
        If Not ReplayMode Then
            If CurrentStage < Stages.Count - 1 Then
                Dim seed As Double = Date.Now.Millisecond + Date.Now.Second * 1000
                Rnd(-1)
                Randomize(seed)
                If CurrentStage >= 0 Then
                    Stages(CurrentStage).Unload()
                End If
                CurrentStage += 1
                Stages(CurrentStage).Load()
                Replays.Add(New Replay(seed))
                Replays.Last.PropertyData.Add(Score)
                Replays.Last.PropertyData.Add(Life)
                Replays.Last.PropertyData.Add(LifePiece)
                Replays.Last.PropertyData.Add(Spell)
                Replays.Last.PropertyData.Add(SpellPiece)
                Replays.Last.PropertyData.Add(Power)
                Replays.Last.PropertyData.Add(PointValue)
                Replays.Last.PropertyData.Add(Graze)
                _CurrentStage = Stages(CurrentStage)
            Else
                RaiseEvent GameClear()
            End If
        Else
            If CurrentStage < Stages.Count - 1 Then
                Dim seed As Double = Replays(CurrentStage + 1).Seed
                Rnd(-1)
                Randomize(seed)
                If CurrentStage >= 0 Then
                    Stages(CurrentStage).Unload()
                End If
                CurrentStage += 1
                Stages(CurrentStage).Load()

                Score = Replays(CurrentStage).PropertyData(0)
                Life = Replays(CurrentStage).PropertyData(1)
                LifePiece = Replays(CurrentStage).PropertyData(2)
                Spell = Replays(CurrentStage).PropertyData(3)
                SpellPiece = Replays(CurrentStage).PropertyData(4)
                Power = Replays(CurrentStage).PropertyData(5)
                PointValue = Replays(CurrentStage).PropertyData(6)
                Graze = Replays(CurrentStage).PropertyData(7)
                _CurrentStage = Stages(CurrentStage)
            Else
                RaiseEvent GameClear()
            End If
        End If


    End Sub
    ''' <summary>
    ''' 添加对象
    ''' </summary>
    ''' <param name="obj">要添加的内容</param>
    Public Shared Sub Add(obj As GameObject)
        Objects_Add.Add(obj)
    End Sub
    Public Shared Sub Player_GameOver()
        RaiseEvent GameOver()
    End Sub
    Private Shared Sub RenderMissFrame()
        Static PX, PY As Double
        If MissFrame = 1 Then
            PX = Player.X
            PY = Player.Y
            RC_inv.Visibility = Visibility.Visible
            For i = 0 To 5
                EG_inv(i).RadiusX = 0
                EG_inv(i).RadiusY = 0
            Next
        End If
        If MissFrame = 80 Then
            RC_inv.Visibility = Visibility.Hidden
        End If
        Dim r As Double = 1.1 ^ MissFrame
        EG_inv(0).Center = New Point(PX, PY)
        EG_inv(0).RadiusX = 2 * r
        EG_inv(0).RadiusY = 2 * r
        EG_inv(1).Center = New Point(PX + r * 0.8 + 10, PY)
        EG_inv(2).Center = New Point(PX - r * 0.8 - 10, PY)
        EG_inv(3).Center = New Point(PX, PY - r * 0.8 - 10)
        EG_inv(4).Center = New Point(PX, PY + r * 0.8 + 10)
        For i = 1 To 4
            EG_inv(i).RadiusX = 1.5 * r
            EG_inv(i).RadiusY = 1.5 * r
        Next
        If MissFrame > 20 Then
            Dim r2 As Double = 1.1 ^ (MissFrame - 20)
            EG_inv(5).Center = New Point(PX, PY)
            EG_inv(5).RadiusX = 2 * r2
            EG_inv(5).RadiusY = 2 * r2
        End If
        MissFrame += 1
    End Sub
End Class
