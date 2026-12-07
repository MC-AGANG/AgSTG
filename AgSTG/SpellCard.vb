''' <summary>
''' 表示Boss的符卡<br/>
''' 此类只能作为继承类使用
''' </summary>
Public MustInherit Class SpellCard
    ''' <summary>
    ''' 获取或设置符卡是否正在运行
    ''' </summary>
    ''' <returns></returns>
    Public Property IsEnabled As Boolean = False
    ''' <summary>
    ''' 获取或设置符卡已运行时间
    ''' </summary>
    ''' <returns></returns>
    Public Property Ticks As Long = 0
    ''' <summary>
    ''' 获取或设置符卡的所有者
    ''' </summary>
    ''' <returns></returns>
    Public Property Owner As Enemy.Boss
    ''' <summary>
    ''' 获取或设置符卡名称
    ''' </summary>
    ''' <returns></returns>
    Public Property Name As String
    ''' <summary>
    ''' 获取或设置符卡类型
    ''' </summary>
    ''' <returns></returns>
    Public Property Type As SpellType
    ''' <summary>
    ''' 获取或设置符卡是否拥有非符阶段
    ''' </summary>
    ''' <returns></returns>
    Public Property HaveUsual As Boolean
    ''' <summary>
    ''' 获取或设置符卡有几个阶段（不包括非符，时符无效）
    ''' </summary>
    Public Property StageCount As Byte
    ''' <summary>
    ''' 获取或设置符卡掉落物
    ''' </summary>
    ''' <returns></returns>
    Public Property Items As String
    ''' <summary>
    ''' 获取或设置非符血量
    ''' </summary>
    ''' <returns></returns>
    Public Property UsualHP As Double
    ''' <summary>
    ''' 获取或设置非符时间限制
    ''' </summary>
    ''' <returns></returns>
    Public Property UsualTime As Integer
    ''' <summary>
    ''' 获取或设置符卡血量
    ''' </summary>
    ''' <returns></returns>
    Public Property SpellHP As Double
    ''' <summary>
    ''' 获取或设置符卡时间限制
    ''' </summary>
    ''' <returns></returns>
    Public Property SpellTime As Integer
    ''' <summary>
    ''' 获取或设置击破符卡后的加分
    ''' </summary>
    ''' <returns></returns>
    Public Property Score As Long
    ''' <summary>
    ''' 获取或设置是否处于符卡阶段
    ''' </summary>
    ''' <returns></returns>
    Public Property AtSpell As Boolean = False
    ''' <summary>
    ''' 获取或设置符卡名用于展示
    ''' </summary>
    ''' <returns></returns>
    Public Property SpellName As String
    ''' <summary>
    ''' 获取或设置符卡对应Boss的立绘
    ''' </summary>
    ''' <returns></returns>
    Public Property Illustration As ImageBrush = Nothing
    ''' <summary>
    ''' 获取或设置这张符卡是否会受到bomb的伤害
    ''' </summary>
    ''' <returns></returns>
    Public Property NoBomb As Boolean = False
    Public StagePercent() As Double
    ''' <summary>
    ''' 控制符卡的行为<br/>
    ''' 所有符卡必须重写这个方法
    ''' </summary>
    Public Overridable Sub Render()
        If Ticks = 0 Then
            If Not HaveUsual Then
                AtSpell = True
                Owner.HP = SpellHP
                For Each w In Owner.Wings
                    w.HP = SpellHP
                Next
            End If
        ElseIf Ticks = 1 Then
            STG.timerarea.Visibility = Visibility.Visible
        End If
        If AtSpell Then
            If Ticks = 1 Then
                If STG.ScoreRecord IsNot Nothing Then
                    Dim flag As Boolean = False
                    For Each sc In STG.ScoreRecord.SpellCards
                        If sc.ClassName = Me.GetType.Name AndAlso sc.SpellName = SpellName Then
                            STG.SpellCardLabel.Show(SpellName, sc.Success & "/" & sc.Total, Illustration)
                            flag = True
                            Exit For
                        End If
                    Next
                    If Not flag Then
                        STG.ScoreRecord.SpellCards.Add(New Core.SpellCardHistory With {.ClassName = Me.GetType.Name, .SpellName = SpellName, .Total = 0, .Success = 0})
                        STG.SpellCardLabel.Show(SpellName, "0/0", Illustration)
                    End If
                Else
                    STG.SpellCardLabel.Show(SpellName)
                End If
                STG.bonusfail = False
            ElseIf Ticks > 1 Then
                If STG.bonusfail = True Then
                    Score = 0
                End If
            End If
            If Score - 20 > 0 AndAlso Type = SpellType.Life Then
                Score -= 20
            End If
            STG.UpdateTime(SpellTime - Ticks)
            If Ticks > SpellTime Then
                If Type = SpellType.Time Then
                    Owner.SpellFinish(True)
                Else
                    Owner.SpellFinish(False)
                End If
                STG.timerarea.Visibility = Visibility.Hidden
            End If
            STG.SpellCardLabel.Update(Score)
            If NoBomb Then
                If STG.Player.SpellFrame > 0 Then
                    Owner.Defence = 1
                    For Each w In Owner.Wings
                        w.Defence = 1
                    Next
                ElseIf Owner.Defence = 1 Then
                    Owner.Defence = 0
                    For Each w In Owner.Wings
                        w.Defence = 0
                    Next
                End If
            End If
        Else
            STG.UpdateTime(UsualTime - Ticks)
            If Ticks > UsualTime Then
                Owner.SpellFinish(False)
                STG.timerarea.Visibility = Visibility.Hidden
            End If
        End If
    End Sub
    Public Sub New(Owner As Enemy.Boss)
        Me.Owner = Owner
    End Sub
    ''' <summary>
    ''' 符卡或非符阶段被击破
    ''' </summary>
    ''' <returns>是否要进入下一张符卡</returns>
    Public Overridable Function Break() As Boolean
        If Type = SpellType.None Then
            IsEnabled = False
            STG.timerarea.Visibility = Visibility.Hidden
            STG.NameArea.Break()
            Return True
        Else
            If AtSpell Then
                IsEnabled = False
                STG.timerarea.Visibility = Visibility.Hidden
                STG.NameArea.Break()
                If STG.ScoreRecord IsNot Nothing Then
                    For Each sc In STG.ScoreRecord.SpellCards
                        If sc.ClassName = Me.GetType.Name AndAlso sc.SpellName = SpellName Then
                            sc.Total += 1
                            If Score > 0 Then
                                sc.Success += 1
                            End If
                            Exit For
                        End If
                    Next
                End If
                If Owner.Defence = 1 Then
                    Owner.Defence = 0
                    For Each w In Owner.Wings
                        w.Defence = 0
                    Next
                End If
                Return True
            Else
                Ticks = 0
                AtSpell = True
                Owner.HP = SpellHP
                For Each w In Owner.Wings
                    w.HP = SpellHP
                Next
                Return False
            End If
        End If

    End Function
End Class
''' <summary>
''' 枚举符卡类型
''' </summary>
Public Enum SpellType As Byte
    ''' <summary>
    ''' 仅非符
    ''' </summary>
    None = 0
    ''' <summary>
    ''' 普通符卡
    ''' </summary>
    Life = 1
    ''' <summary>
    ''' 时符
    ''' </summary>
    Time = 2
End Enum