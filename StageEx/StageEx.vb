Imports System.Math
Imports System.Runtime.CompilerServices
Imports System.Threading.Channels
Imports AgSTG
Imports ManagedBass
Imports ResourcePack.TH07
Public Class StageEx
    Inherits Stage
    Public Shared BG As StageExbg
    Public Shared EndFrame As Integer = 0
    Public Shared finished As Boolean = False
    Private EnemySpawn As Action
    Sub New(Difficulty As Difficulty)
        MyBase.New(Difficulty)
        Select Case Difficulty
            Case Difficulty.Extra
                EnemySpawn = AddressOf EnemySpawnEx
        End Select
    End Sub
    Public Overrides Sub Initialize()
        Reset()
    End Sub

    Public Overrides Sub Action()
        EnemySpawn()
        BG.Render()
        If Ticks = 0 Then
            Showmusic("今昔幻想郷 ～ Flower Land")
        End If
        If Ticks <= 100 Then
            BG.Opacity = Ticks / 100
        End If
        If EndFrame > 0 Then
            If EndFrame < 120 Then
                EndFrame += 1
                If EndFrame > 20 Then
                    BG.Opacity = (120 - EndFrame) / 100
                End If
            Else
                EndFrame = 0
                STG.NextStage()
            End If
        End If
        If finished AndAlso STG.DialogArea.Finished Then
            EndFrame = 1
            finished = False
        End If
    End Sub
    Public Overrides Sub Reset()
        MyBase.Reset()
        Background = New StageExbg
        BG = Background
        finished = False
        EndFrame = 0
    End Sub

    Private Sub EnemySpawnEx()
        Select Case Ticks
            Case 120
                STG.Add(New Item("8", 192, 224))
                Ticks = 11200
                BG.Ticks = 11200
            Case 400
                For i = 0 To 3
                    STG.Add(New Enemy(EnemyType.小妖精, 0, i * 16, 192 - i * 16, 5, "0000", 400, 2, 90) With {.Act = AddressOf .EXW1})
                    STG.Add(New Enemy(EnemyType.小妖精, 1, 384 - i * 16, 192 - i * 16, 5, "0000", 400, 2, 270) With {.Act = AddressOf .EXW1})
                Next
            Case 700
                For i = 0 To 3
                    STG.Add(New Enemy(EnemyType.小妖精, 1, i * 16, 128 - i * 16, 5, "0000", 400, 2, 90) With {.Act = AddressOf .EXW2})
                    STG.Add(New Enemy(EnemyType.小妖精, 0, 384 - i * 16, 128 - i * 16, 5, "0000", 400, 2, 270) With {.Act = AddressOf .EXW2})
                Next
            Case 1000 To 1135
                If Ticks Mod 15 = 0 Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 0, -48, 100, 5, "0011", 300, 3, 90) With {.Act = AddressOf .EXW3})
                End If
            Case 1300 To 1435
                If Ticks Mod 15 = 0 Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 1, 432, 100, 5, "0011", 300, 3, 270) With {.Act = AddressOf .EXW3})
                End If
            Case 1600 To 1735
                If Ticks Mod 15 = 0 Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 0, -48, 100, 5, "0011", 300, 3, 90) With {.Act = AddressOf .EXW3})
                    STG.Add(New Enemy(EnemyType.阴阳玉, 1, 432, 100, 5, "0011", 300, 3, 270) With {.Act = AddressOf .EXW3})
                End If
            Case 1800 To 2150
                If Ticks Mod 50 = 0 Then
                    STG.Add(New Enemy(EnemyType.小妖精, Int(Rnd() * 4), 64 + Rnd() * 256, 0, 20, "1100", 300, 1.2, 150 + Rnd() * 60) With {.Act = AddressOf .EXW4})
                End If
            Case 2200 To 2385
                If Ticks Mod 15 = 0 Then
                    STG.Add(New Enemy(EnemyType.小妖精, Int(Rnd() * 4), 64 + Rnd() * 256, 0, 20, "1100", 300, 1.2, 150 + Rnd() * 60) With {.Act = AddressOf .EXW4})
                End If
            Case 2500
                STG.Add(New Enemy(EnemyType.中蝴蝶, 0, 96, 0, 100, "11110000", 300, 2, 180) With {.Act = AddressOf .EXW5})
                STG.Add(New Enemy(EnemyType.中蝴蝶, 0, 288, 0, 100, "11110000", 300, 2, 180) With {.Act = AddressOf .EXW5})
            Case 2600 To 2750
                If Ticks Mod 50 = 0 Then
                    STG.Add(New Enemy(EnemyType.中蝴蝶, 0, 96 + Rnd() * 192, 0, 50, "11110000", 200, 2, 180) With {.Act = AddressOf .EXW5})
                End If
            Case 2800
                For i = 64 To 256 Step 64
                    STG.Add(New Enemy(EnemyType.中蝴蝶, 0, i, 0, 40, "11110000", 200, 2, 180) With {.Act = AddressOf .EXW5})
                Next
            Case 2950
                For i = 320 To 128 Step -64
                    STG.Add(New Enemy(EnemyType.中蝴蝶, 0, i, 0, 40, "11110000", 200, 2, 180) With {.Act = AddressOf .EXW5, .Tag = "1"})
                Next
            Case 3100
                For i = 64 To 256 Step 64
                    STG.Add(New Enemy(EnemyType.中蝴蝶, 0, i, 0, 40, "11110000", 200, 2, 180) With {.Act = AddressOf .EXW5})
                Next
            Case 3250
                For i = 320 To 128 Step -64
                    STG.Add(New Enemy(EnemyType.中蝴蝶, 0, i, 0, 40, "11110000", 200, 2, 180) With {.Act = AddressOf .EXW5, .Tag = "1"})
                Next
            Case 3400
                For i = 0 To 3
                    STG.Add(New Enemy(EnemyType.小妖精, 1, i * 16, 128 - i * 16, 5, "1100", 400, 2, 90) With {.Act = AddressOf .EXW6})
                    STG.Add(New Enemy(EnemyType.小妖精, 0, 384 - i * 16, 128 - i * 16, 5, "1100", 400, 2, 270) With {.Act = AddressOf .EXW6})
                Next
            Case 3600
                Dim b As New Enemy.Boss(9, 128, 0) With {.Init = AddressOf .EXB9I, .Act = AddressOf .EXB9A}
                STG.Add(b)
                STG.Add(New Enemy.WingBoss(10, 256, 0, b) With {.Init = AddressOf .EXB10I, .Act = AddressOf .EXB10A})
            Case 6000 To 8700
                If Not STG.BossAttack Then
                    If Ticks Mod 600 = 0 Then
                        For i = 64 To 256 Step 64
                            STG.Add(New Enemy(EnemyType.中蝴蝶, 0, i, 0, 40, "1111", 200, 2, 180) With {.Act = AddressOf .EXW5})
                        Next
                    ElseIf Ticks Mod 300 = 0 Then
                        For i = 320 To 128 Step -64
                            STG.Add(New Enemy(EnemyType.中蝴蝶, 0, i, 0, 40, "1111", 200, 2, 180) With {.Act = AddressOf .EXW5, .Tag = "1"})
                        Next
                    End If
                End If
            Case 9000 To 9135
                If Ticks Mod 15 = 0 AndAlso Not STG.BossAttack Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 0, -48, 100, 5, "0011", 300, 3, 90) With {.Act = AddressOf .EXW3})
                End If
            Case 9300 To 9435
                If Ticks Mod 15 = 0 AndAlso Not STG.BossAttack Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 1, 432, 100, 5, "0011", 300, 3, 270) With {.Act = AddressOf .EXW3})
                End If
            Case 9600 To 10490
                If Ticks Mod 120 = 0 AndAlso Not STG.BossAttack Then
                    STG.Add(New Enemy(EnemyType.小蝴蝶, 1, 64 + Rnd() * 256, 32 + Rnd() * 128, 50, "11110000", 200) With {.Act = AddressOf .EXW7})
                ElseIf Ticks Mod 60 = 0 Then
                    STG.Add(New Enemy(EnemyType.小蝴蝶, 1, 64 + Rnd() * 256, 32 + Rnd() * 128, 50, "11110000", 200) With {.Act = AddressOf .EXW8})
                End If
            Case 10600 To 10635
                If Ticks Mod 15 = 0 AndAlso Not STG.BossAttack Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 0, -48, 100, 5, "0011", 300, 3, 90) With {.Act = AddressOf .EXW3})
                End If
            Case 10900 To 11035
                If Ticks Mod 15 = 0 AndAlso Not STG.BossAttack Then
                    STG.Add(New Enemy(EnemyType.阴阳玉, 1, 432, 100, 5, "0011", 300, 3, 270) With {.Act = AddressOf .EXW3})
                End If
            Case 11500
                Dim b As New Enemy.Boss(15, 192, -128) With {.Init = AddressOf .EXB15I, .Act = AddressOf .EXB15A}
                STG.Add(b)
                STG.Add(New Enemy.WingBoss(16, 192, -128, b) With {.Init = AddressOf .EXB16I, .Act = AddressOf .EXB16A})
                STG.Add(New Enemy.WingBoss(11, 192, 0, b) With {.Init = AddressOf .EXB11I, .Act = AddressOf .EXB11A})
                STG.Add(New Enemy.WingBoss(12, 192, -128, b) With {.Init = AddressOf .EXB12I, .Act = AddressOf .EXB12A})
                STG.Add(New Enemy.WingBoss(13, 192, -128, b) With {.Init = AddressOf .EXB13I, .Act = AddressOf .EXB13A})
                STG.Add(New Enemy.WingBoss(14, 192, -128, b) With {.Init = AddressOf .EXB14I, .Act = AddressOf .EXB14A})
        End Select
    End Sub

End Class
Public Class B9S0
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "弦乐「风暴的合奏」"
        Illustration = Textures.illustrations(6)(8)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)
                    If Ticks Mod 50 = 0 Then
                        Dim px As Double = Rnd() * 64 - 32
                        Dim py As Double = Rnd() * 64 - 32
                        Dim r As Double = Rnd() * 360
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.小玉, BulletColor.蓝, .X + px, .Y + py, 1.5, i + r, 0) With {.Tag = r / 3600, .Act = AddressOf .B9S0B1, .SoundEffect = ResourcePack.Sounds.kira01})
                        Next
                    End If
                End With
                With Owner
                    Dim t = (Ticks - 61) Mod 300
                    If t = 0 Then
                        ResourcePack.Sounds.PlaySound(ResourcePack.Sounds.lazer00, 0.5)
                    End If
                    If t < 60 AndAlso t Mod 2 = 0 Then
                        For i = 0 To 4
                            STG.Add(New Bullet(BulletType.点弹, BulletColor.黄, .X, .Y, 4, 280 + i * 10, 0) With {.Act = AddressOf .B9S0B2, .Tag = i, .SoundEffect = -1})
                        Next
                    End If
                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)

            ElseIf Ticks > 30 Then
                If Ticks Mod 3 = 0 Then
                    With Owner
                        STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 2, (Ticks \ 3) * 60 + Ticks, 0) With {.Act = AddressOf .B9S0B4})
                    End With
                    With Owner.Wings(0)
                        STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 2, (Ticks \ 3) * 60 - Ticks, 0) With {.Act = AddressOf .B9S0B4})
                    End With
                End If
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then

        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B9S1
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = False
        Items = "000000000011111111114"
        SpellName = "弦乐「净琉璃世界」"
        Illustration = Textures.illustrations(6)(8)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Ticks = 0 Then
            Owner.IsEnabled = True
            Owner.Wings(0).IsEnabled = True
            Owner.MoveTo(64, 160, 30)
            Owner.Wings(0).MoveTo(320, 160, 30)
        ElseIf Ticks > 60 Then
            Dim t = (Ticks - 60) Mod 1500
            If t < 720 Then
                If t Mod 8 = 0 Then
                    With Owner
                        STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 2, Ticks, 0) With {.Act = AddressOf .B9S1B1})
                    End With
                End If
                If Ticks Mod 3 = 0 Then
                    With Owner.Wings(0)
                        STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 2, (Ticks \ 3) * 60 - Ticks, 0) With {.Act = AddressOf .B9S0B4})
                    End With
                End If
            ElseIf t > 750 AndAlso t < 1470 Then
                If t Mod 8 = 0 Then
                    With Owner.Wings(0)
                        STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 2, -Ticks, 0) With {.Act = AddressOf .B9S1B1})
                    End With
                End If
                If Ticks Mod 3 = 0 Then
                    With Owner
                        STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 2, (Ticks \ 3) * 60 + Ticks, 0) With {.Act = AddressOf .B9S0B4})
                    End With
                End If
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then

        End If
        Return MyBase.Break()
    End Function
End Class

Public Class B15S0
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "妖妖梦"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu16)
                Bass.ChannelSetPosition(Sounds.mu16, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu16
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(0)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu16))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S1
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "永夜抄"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu17)
                Bass.ChannelSetPosition(Sounds.mu17, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu17
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(1)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu17))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S2
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "花映冢"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu18)
                Bass.ChannelSetPosition(Sounds.mu18, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu18
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(2)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu18))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S3
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "风神录"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu19)
                Bass.ChannelSetPosition(Sounds.mu19, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu19
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(3)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu19))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S4
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "星莲船"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu20)
                Bass.ChannelSetPosition(Sounds.mu20, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu20
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(4)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu20))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S5
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "神灵庙"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu21)
                Bass.ChannelSetPosition(Sounds.mu21, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu21
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(5)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu21))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S6
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "绀珠传"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu22)
                Bass.ChannelSetPosition(Sounds.mu22, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu22
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(6)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu22))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S7
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "旧作"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu23)
                Bass.ChannelSetPosition(Sounds.mu23, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu23
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(7)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu23))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S8
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "天空璋"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu24)
                Bass.ChannelSetPosition(Sounds.mu24, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu24
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(8)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu24))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S9
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        UsualHP = 3200
        UsualTime = 2400
        SpellHP = 3200
        SpellTime = 2400
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "凭依华"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)

                End With
                With Owner

                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(160, 128, 30)
                Owner.Wings(0).MoveTo(224, 128, 30)
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(9)
            ElseIf Ticks > 30 Then

            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
        End If
        Return MyBase.Break()
    End Function
End Class
Module StExEnm
    <Extension>
    Sub EXW1(e As Enemy)
        With e
            If .Ticks Mod 8 = 0 AndAlso .IsEnabled Then
                If .Color = 0 Then
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 3))
                Else
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 3))
                End If
            End If

        End With
    End Sub
    <Extension>
    Sub EXW2(e As Enemy)
        With e
            If .Ticks Mod 8 = 0 AndAlso .IsEnabled Then
                If .Color = 0 Then
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 3, -15))
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 3, 15))
                Else
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 3, -15))
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 3, 15))
                End If
            End If

        End With
    End Sub
    <Extension>
    Sub EXW3(e As Enemy)
        With e
            If .Ticks Mod 20 = 0 AndAlso .IsEnabled Then
                For i = 0 To 270 Step 90
                    For j = 0 To 5
                        STG.Add(New Bullet(BulletType.点弹, BulletColor.天蓝, .X, .Y, 2 + j / 5, i))
                    Next
                Next
            End If
        End With
    End Sub

    <Extension>
    Sub EXW4(e As Enemy)
        With e
            If .Ticks = 80 Then
                .Speed = 0
            ElseIf .Ticks = 150 Then
                For i = 0 To 2
                    For j = -80 To 80 Step 40
                        STG.Add(New Bullet(BulletType.小玉, BulletColor.蓝, .X, .Y, 1 + i * 0.8, j))
                    Next
                Next
            ElseIf .Ticks = 200 Then
                .Speed = -1
            End If
        End With
    End Sub
    <Extension>
    Sub EXW5(e As Enemy)
        With e
            If .Ticks = 50 Then
                .Speed = 0
            ElseIf .Ticks > 80 AndAlso .IsEnabled Then
                If .Ticks Mod 8 = 0 Then
                    If .Tag = "1" Then
                        For i = 0 To 300 Step 60
                            STG.Add(New Bullet(BulletType.米弹, BulletColor.绿, .X, .Y, 1.5, .Ticks + i, 0))
                        Next
                    Else
                        For i = 0 To 300 Step 60
                            STG.Add(New Bullet(BulletType.米弹, BulletColor.蓝, .X, .Y, 1.5, .Ticks + i, 0))
                        Next
                    End If

                End If
            End If
        End With
    End Sub
    <Extension>
    Sub EXW6(e As Enemy)
        With e
            If .Ticks Mod 8 = 0 AndAlso .IsEnabled Then
                If .Color = 0 Then
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 3, -20))
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 3))
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.蓝, .X, .Y, 3, 20))
                Else
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 3, -20))
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 3))
                    STG.Add(New Bullet(BulletType.环弹, BulletColor.红, .X, .Y, 3, 20))
                End If
            End If

        End With
    End Sub

    <Extension>
    Public Sub EXB9I(e As Enemy.Boss)
        With e
            For i = 0 To 7
                .NormalTextures.Add(Textures.boss(9, i))
            Next
            For i = 8 To 14
                .MoveTextures.Add(Textures.boss(9, i))
            Next
            .SpellCards.Add(New B9S0(e))
            .SpellCards.Add(New B9S1(e))
            .Layer3.Height = 96
            .Layer3.Width = 64
            .Layer3_scale.CenterX = 32
            Canvas.SetLeft(.Layer3, 32)
            Canvas.SetTop(.Layer3, 16)
            .Layer3.Fill = Textures.boss(10, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB9A(e As Enemy.Boss)
        With e
            Static started As Boolean = False
            If .Ticks = 0 Then
                started = False
                Dim s() As String
                .MoveTo(128, 128, 60)
                If STG.Player.PlayerType = PlayerType.灵梦 Then
                    Texts.dialog0701a.ReadLine()
                    s = Texts.dialog0701a.ReadLine().Split(",")
                    STG.DialogArea.LoadPlayer(Textures.illustrations(s(0)))
                    STG.DialogArea.LoadEnemy(Textures.illustrations(s(1)))
                    STG.DialogArea.LoadDialog(Texts.dialog0701a)
                    STG.DialogArea.Show()
                Else
                    Texts.dialog0701b.ReadLine()
                    s = Texts.dialog0701b.ReadLine().Split(",")
                    STG.DialogArea.LoadPlayer(Textures.illustrations(s(0)))
                    STG.DialogArea.LoadEnemy(Textures.illustrations(s(1)))
                    STG.DialogArea.LoadDialog(Texts.dialog0701b)
                    STG.DialogArea.Show()
                End If
            End If
            If STG.DialogArea.Finished AndAlso Not started Then
                started = True
                .IsEnabled = True
                STG.NameArea.Initialize("Tsukumo Sisters", 2)
                .NextSpell()
            End If
        End With
    End Sub
    <Extension>
    Public Sub EXB10I(e As Enemy.WingBoss)
        With e
            For i = 0 To 7
                .NormalTextures.Add(Textures.boss(10, i))
            Next
            For i = 8 To 15
                .MoveTextures.Add(Textures.boss(10, i))
            Next
            .Layer3.Height = 80
            .Layer3.Width = 64
            .Layer3_scale.CenterX = 32
            Canvas.SetLeft(.Layer3, 32)
            Canvas.SetTop(.Layer3, 24)
            .Layer3.Fill = Textures.boss(10, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB10A(e As Enemy.WingBoss)
        With e
            If .Ticks = 0 Then
                .MoveTo(256, 128, 60)
            End If
        End With
    End Sub
    <Extension>
    Public Sub B9S0B1(e As Bullet)
        With e
            If .Ticks < 8 Then
                .Speed += 0.01
            ElseIf .Ticks < 150 Then
                .Speed -= 0.005
            End If
            .Direction += Val(.Tag)
        End With
    End Sub
    <Extension>
    Public Sub B9S0B2(e As Bullet)
        With e
            If .Direction > 120 Then
                .Direction -= 4 + .Tag * 0.3
            Else
                .Direction = 120
                If Rnd() > 0.998 Then
                    STG.Add(New Bullet(BulletType.小玉, BulletColor.红, .X + Rnd() * 8 - 4, .Y + Rnd() * 8 - 4, 0, 130 + Rnd() * 100, 0) With {.Act = AddressOf .B9S0B3, .SoundEffect = ResourcePack.Sounds.kira01})
                End If
            End If
        End With
    End Sub
    <Extension>
    Public Sub B9S0B3(e As Bullet)
        With e
            If .Ticks > 50 Then
                .Speed += 0.02
            End If
        End With
    End Sub
    <Extension>
    Public Sub B9S0B4(e As Bullet)
        With e
            If .BulletColor = BulletColor.红 Then
                .Direction += 0.3
            Else
                .Direction -= 0.3
            End If
        End With
    End Sub
    <Extension>
    Public Sub B9S1B1(e As Bullet)
        With e
            If .X < 8 Then
                .Direction = 360 - .Direction
            ElseIf .X > 376 Then
                .Direction = 360 - .Direction
            ElseIf .Y < 8 Then
                .Direction = 180 - .Direction
            End If
        End With
    End Sub
    <Extension>
    Sub EXW7(e As Enemy)
        With e
            If .Ticks Mod 5 = 0 AndAlso .IsEnabled Then
                Dim r As Double = Rnd() * 72
                For i = 0 To 288 Step 72
                    STG.Add(New Bullet(BulletType.小玉, BulletColor.黄, .X, .Y, 2, i + r, 0))
                Next
            End If
        End With
    End Sub
    <Extension>
    Sub EXW8(e As Enemy)
        With e
            If .Ticks Mod 60 = 0 AndAlso .IsEnabled Then
                For i = 0 To 300 Step 60
                    STG.Add(New Bullet(BulletType.中玉, 3, .X, .Y, 4, i))
                Next
            End If
        End With
    End Sub
    <Extension>
    Public Sub EXB11I(e As Enemy.WingBoss)
        With e
            For i = 0 To 3
                .NormalTextures.Add(Textures.boss(11, i))
            Next
            .Layer3.Width = 80
            .Layer3.Height = 96
            .Layer3_scale.CenterX = 40
            Canvas.SetLeft(.Layer3, 24)
            Canvas.SetTop(.Layer3, 16)
            .Layer3.Fill = Textures.boss(1, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB11A(e As Enemy.WingBoss)
        With e
            If .Ticks = 0 Then
                .MoveToCenter(30)
            End If
        End With
    End Sub
    <Extension>
    Public Sub EXB12I(e As Enemy.WingBoss)
        With e
            For i = 0 To 0
                .NormalTextures.Add(Textures.boss(12, i))
            Next
            .Layer3.Width = 48
            .Layer3.Height = 72
            .Layer3_scale.CenterX = 24
            Canvas.SetLeft(.Layer3, 40)
            Canvas.SetTop(.Layer3, 28)
            .Layer3.Fill = Textures.boss(12, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB12A(e As Enemy.WingBoss)
        With e

        End With
    End Sub
    <Extension>
    Public Sub EXB13I(e As Enemy.WingBoss)
        With e
            For i = 0 To 0
                .NormalTextures.Add(Textures.boss(13, i))
            Next
            .Layer3.Width = 48
            .Layer3.Height = 72
            .Layer3_scale.CenterX = 24
            Canvas.SetLeft(.Layer3, 40)
            Canvas.SetTop(.Layer3, 28)
            .Layer3.Fill = Textures.boss(13, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB13A(e As Enemy.WingBoss)
        With e

        End With
    End Sub
    <Extension>
    Public Sub EXB14I(e As Enemy.WingBoss)
        With e
            For i = 0 To 0
                .NormalTextures.Add(Textures.boss(14, i))
            Next
            .Layer3.Width = 48
            .Layer3.Height = 72
            .Layer3_scale.CenterX = 24
            Canvas.SetLeft(.Layer3, 40)
            Canvas.SetTop(.Layer3, 28)
            .Layer3.Fill = Textures.boss(14, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB14A(e As Enemy.WingBoss)
        With e

        End With
    End Sub
    <Extension>
    Public Sub EXB15I(e As Enemy.Boss)
        With e
            For i = 0 To 7
                .NormalTextures.Add(Textures.boss(15, i))
            Next
            For i = 8 To 11
                .MoveTextures.Add(Textures.boss(15, i))
            Next
            .SpellCards.Add(New B15S0(e))
            .SpellCards.Add(New B15S1(e))
            .SpellCards.Add(New B15S2(e))
            .SpellCards.Add(New B15S3(e))
            .SpellCards.Add(New B15S4(e))
            .SpellCards.Add(New B15S5(e))
            .SpellCards.Add(New B15S6(e))
            .SpellCards.Add(New B15S7(e))
            .SpellCards.Add(New B15S8(e))
            .SpellCards.Add(New B15S9(e))
            .Layer3.Width = 80
            .Layer3.Height = 112
            .Layer3_scale.CenterX = 40
            Canvas.SetLeft(.Layer3, 24)
            Canvas.SetTop(.Layer3, 8)
            .Layer3.Fill = Textures.boss(15, 0)
            STG.ClearBullet()
            STG.BackLayer_BlackHole.Position = New Point(0.5, -0.5)
        End With
    End Sub
    <Extension>
    Public Sub EXB15A(e As Enemy.Boss)
        With e
            Static started As Boolean = False
            If .Ticks = 0 Then
                started = False
                Dim s() As String
                If STG.Player.PlayerType = PlayerType.灵梦 Then
                    Texts.dialog0702a.ReadLine()
                    s = Texts.dialog0702a.ReadLine().Split(",")
                    STG.DialogArea.LoadPlayer(Textures.illustrations(s(0)))
                    STG.DialogArea.LoadEnemy(Textures.illustrations(s(1)))
                    STG.DialogArea.LoadDialog(Texts.dialog0702a)
                    STG.DialogArea.Show()
                Else
                    Texts.dialog0702b.ReadLine()
                    s = Texts.dialog0702b.ReadLine().Split(",")
                    STG.DialogArea.LoadPlayer(Textures.illustrations(s(0)))
                    STG.DialogArea.LoadEnemy(Textures.illustrations(s(1)))
                    STG.DialogArea.LoadDialog(Texts.dialog0702b)
                    STG.DialogArea.Show()
                End If
                AddHandler STG.DialogArea.Changed, AddressOf ExDialog_Changed
            End If
            If STG.DialogArea.Finished AndAlso Not started Then
                started = True
                .IsEnabled = True
                STG.NameArea.Initialize("Yorigami Sisters", 10)
                .NextSpell()
                RemoveHandler STG.DialogArea.Changed, AddressOf ExDialog_Changed
            End If
        End With
    End Sub
    <Extension>
    Public Sub EXB16I(e As Enemy.WingBoss)
        With e
            For i = 0 To 8
                .NormalTextures.Add(Textures.boss(16, i))
            Next
            For i = 9 To 13
                .MoveTextures.Add(Textures.boss(16, i))
            Next
            .Layer3.Height = 96
            .Layer3.Width = 96
            .Layer3_scale.CenterX = 48
            Canvas.SetLeft(.Layer3, 16)
            Canvas.SetTop(.Layer3, 16)
            .Layer3.Fill = Textures.boss(16, 0)
            STG.ClearBullet()
        End With
    End Sub
    <Extension>
    Public Sub EXB16A(e As Enemy.WingBoss)
        With e

        End With
    End Sub
    Public Sub ExDialog_Changed(position As Integer, speaker As Speakers)
        If position = 2 Then
            For Each target In STG.SearchEnemy
                If target.EnemyType = EnemyType.Boss僚机 Then
                    If target.Color = 12 Then
                        CType(target, Enemy.WingBoss).MoveTo(128, 192, 60)
                    ElseIf target.Color = 13 Then
                        CType(target, Enemy.WingBoss).MoveTo(192, 192, 60)
                    ElseIf target.Color = 14 Then
                        CType(target, Enemy.WingBoss).MoveTo(256, 192, 60)
                    End If
                End If
            Next
        ElseIf position = 6 Then
            For Each target In STG.SearchEnemy
                If target.EnemyType = EnemyType.Boss僚机 Then
                    If target.Color = 11 OrElse target.Color = 12 OrElse target.Color = 13 OrElse target.Color = 14 Then
                        CType(target, Enemy.WingBoss).MoveTo(192, -128, 60)
                    End If
                End If
            Next
        ElseIf position = 7 Then
            For Each target In STG.SearchEnemy
                If target.EnemyType = EnemyType.Boss僚机 Then
                    If target.Color = 11 OrElse target.Color = 12 OrElse target.Color = 13 OrElse target.Color = 14 Then
                        target.Clear()
                    End If
                End If
                StageEx.BG.Stage = 1
                StageEx.BG.Ticks = 0
            Next
            For Each target In STG.SearchEnemy
                If target.EnemyType = EnemyType.Boss Then
                    CType(target, Enemy.Boss).MoveTo(128, 128, 60)
                ElseIf target.EnemyType = EnemyType.Boss僚机 AndAlso target.Color = 16 Then
                    CType(target, Enemy.WingBoss).MoveTo(256, 128, 60)
                End If
            Next
        ElseIf position = 20 Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Stage.Showmusic("今宵是飘逸的利己主义者")
            ResourcePack.Sounds.CurrentMusic = Sounds.mu15
            StageEx.BG.Stage = 2
            StageEx.BG.Ticks = 0
        End If
    End Sub
End Module
