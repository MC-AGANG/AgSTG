Imports System.Math
Imports System.Runtime.CompilerServices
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
            'Case 120
            '    STG.Add(New Item("8", 192, 224))
            '    Ticks = 11200
            '    BG.Ticks = 11200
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
                STG.Add(New Enemy(EnemyType.中蝴蝶, 0, 96, 0, 100, "111100003", 300, 2, 180) With {.Act = AddressOf .EXW5})
                STG.Add(New Enemy(EnemyType.中蝴蝶, 0, 288, 0, 100, "111100005", 300, 2, 180) With {.Act = AddressOf .EXW5})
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
            Case 3600
                For i = 0 To 3
                    STG.Add(New Enemy(EnemyType.小妖精, 1, i * 16, 128 - i * 16, 5, "1100", 400, 2, 90) With {.Act = AddressOf .EXW6})
                    STG.Add(New Enemy(EnemyType.小妖精, 0, 384 - i * 16, 128 - i * 16, 5, "1100", 400, 2, 270) With {.Act = AddressOf .EXW6})
                Next
            Case 3800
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
        Items = "000000000011111111113"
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
            Owner.Wings(0).DropItem("000000000011111111115")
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
        Items = "000000000011111111115"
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
        ElseIf Ticks > 120 Then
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
            Owner.Wings(0).DropItem("000000000011111111113")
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "败家「败我家 -挥霍-」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)
                    If Ticks Mod 90 = 0 Then
                        For i = -75 To 75 Step 25
                            STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 1.5, i) With {.Act = AddressOf .CusTexture1})
                        Next
                    End If
                    If Ticks Mod 100 = 0 Then
                        .DefaultMove(30)
                    End If
                End With
                With Owner
                    If Ticks Mod 25 = 0 Then
                        Dim px As Double = Rnd() * 160 - 80
                        Dim py As Double = Rnd() * 80 - 40
                        For i = -30 To 30 Step 30
                            STG.Add(New Bullet(BulletType.星弹, 0, .X + px, .Y + py, 2, i) With {.Act = AddressOf .CusTexture5})
                        Next
                    End If
                    If Ticks Mod 100 = 50 Then
                        .DefaultMove(30)
                    End If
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
            ElseIf Ticks >= 30 Then
                Dim t As Integer = (Ticks - 30) Mod 1200
                With Owner.Wings(0)
                    If t = 30 Then
                        For i = 0 To 30 Step 15
                            STG.Add(New Bullet.Laser(BulletColor.天蓝, .X, .Y, 90 + i, 16, 400, 450) With {.Act = AddressOf .B15S0B1})
                        Next
                    ElseIf t >= 660 AndAlso t <= 1180 Then
                        If t Mod 15 = 0 Then
                            For i = -30 To 30 Step 15
                                STG.Add(New Bullet(BulletType.鳞弹, BulletColor.蓝, .X, .Y, 1.5, i + Rnd() * 10 - 5 + (t - 840) / 4) With {.Act = AddressOf .B15S0B2})
                            Next
                        End If
                    End If
                End With
                With Owner
                    If t = 630 Then
                        For i = 0 To 30 Step 15
                            STG.Add(New Bullet.Laser(BulletColor.品红, .X, .Y, 270 - i, 16, 400, 450) With {.Act = AddressOf .B15S0B1})
                        Next
                    ElseIf t >= 60 AndAlso t <= 580 Then
                        If t Mod 15 = 0 Then
                            For i = -30 To 30 Step 15
                                STG.Add(New Bullet(BulletType.鳞弹, 0, .X, .Y, 1.5, i + Rnd() * 10 - 5 - (t - 240) / 4) With {.Act = AddressOf .B15S0B2})
                            Next
                        End If
                    End If
                End With
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu16))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).MoveTo(128, 128, 30)
            Owner.MoveTo(256, 128, 30)
            Owner.Wings(0).DropItem("000000000011111111116")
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111117"
        SpellName = "泡沫「点石成金之梦」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks >= 60 Then
                With Owner
                    Dim t = (Ticks - 60) Mod 240
                    If t <= 120 Then
                        If t Mod 15 = 0 Then
                            For i = 0 To 2
                                Dim px As Double = .X + Sin(t / 60 + PI * 2 / 3 * i) * t * 3
                                Dim py As Double = .Y + Cos(t / 60 + PI * 2 / 3 * i) * t * 3
                                If STG.Player.GetDistance(px, py) > 64 Then
                                    STG.Add(New Bullet(BulletType.大玉, 0, px, py, 0, Rnd() * 360, 0) With {.Act = AddressOf .B15S1B1})
                                End If
                                px = .X + Sin(-t / 60 + PI * 2 / 3 * i - 0.1) * t * 2
                                py = .Y + Cos(t / 60 + PI * 2 / 3 * i - 0.1) * t * 2
                                If STG.Player.GetDistance(px, py) > 64 Then
                                    STG.Add(New Bullet(BulletType.大玉, 0, px, py, 0, Rnd() * 360, 0) With {.Act = AddressOf .B15S1B1})
                                End If
                            Next
                        End If
                    ElseIf t = 150 Then
                        .DefaultMove(30)
                    End If
                End With
                With Owner.Wings(0)
                    If Ticks Mod 80 = 0 Then
                        For i = 0 To 350 Step 10
                            STG.Add(New Bullet(BulletType.黑心弹, BulletColor.深蓝, .X, .Y, 1, i))
                        Next
                    End If
                    If Ticks Mod 100 = 0 Then
                        .DefaultMove(30)
                    End If
                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(192, 432, 30)
                Owner.Wings(0).MoveTo(192, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu17)
                Bass.ChannelSetPosition(Sounds.mu17, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu17
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(1)
            ElseIf Ticks > 30 Then
                With Owner.Wings(0)
                    If Ticks Mod 12 = 0 Then
                        For i = 0 To 288 Step 72
                            STG.Add(New Bullet(BulletType.椭弹, 3, .X, .Y, 2.5, Ticks + i, 0) With {.Tag = "1"})
                        Next
                    End If
                End With
                With Owner
                    For Each b In STG.SearchBullet("1")
                        If .GetDistance(b) <= 64 Then
                            b.Background = Textures.cusbullet(4, 2)
                            b.Direction = Rnd() * 360
                            b.Speed = 0.5
                            b.Tag = ""
                        End If
                    Next
                    If Ticks Mod 120 = 0 Then
                        .MoveTo(Rnd() * 384, 432, 100)
                    End If
                End With
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu17))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.MoveTo(192, -128, 30)
            Owner.Wings(0).MoveTo(192, 128, 30)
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "裁决「深陷泥潭」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner.Wings(0)
                    If Ticks Mod 20 = 0 Then
                        Dim s As Double = 1 + Rnd()
                        For i = 0 To 350 Step 10
                            STG.Add(New Bullet(BulletType.滴弹, BulletColor.天蓝, .X, .Y, s, i))
                        Next
                    End If
                    If Ticks Mod 100 = 0 Then
                        .DefaultMove(30)
                    End If
                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.Wings(0).MoveTo(192, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu18)
                Bass.ChannelSetPosition(Sounds.mu18, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu18
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(2)
            ElseIf Ticks > 30 Then
                If Ticks Mod 300 = 60 Then
                    With Owner.Wings(0)
                        STG.Add(New Bullet.Laser(BulletColor.蓝, .X, .Y, 32, 400, 120))
                        STG.Add(New Bullet(BulletType.菌弹, BulletColor.蓝, .X, .Y, 4) With {.Act = AddressOf .B15S2B1, .Tag = "1"})
                        For i = 0 To 30 Step 15
                            STG.Add(New Bullet.Laser(BulletColor.蓝, .X, .Y, 80 - i, 24, 400, 120))
                            STG.Add(New Bullet.Laser(BulletColor.蓝, .X, .Y, 280 + i, 24, 400, 120))
                        Next
                    End With
                ElseIf Ticks Mod 300 = 240 Then
                    Owner.Wings(0).DefaultMove(30)
                End If
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu18))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.MoveTo(192, 128, 30)
            Owner.Wings(0).MoveTo(192, -128, 30)
            Owner.Wings(0).DropItem("000000000011111111116")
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
        UsualTime = 3000
        SpellHP = 3200
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111117"
        SpellName = "幻想「天降横财」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                With Owner
                    If Ticks Mod 40 = 0 Then
                        Dim r As Double = Rnd() * 10
                        For i = 0 To 350 Step 10
                            STG.Add(New Bullet(BulletType.滴弹, BulletColor.橙, .X - 64, .Y, 2, i + 10, 0))
                        Next
                    ElseIf Ticks Mod 40 = 20 Then
                        Dim r As Double = Rnd() * 10
                        For i = 0 To 350 Step 10
                            STG.Add(New Bullet(BulletType.滴弹, BulletColor.黄, .X + 64, .Y, 2, i + 10, 0))
                        Next
                    End If
                End With
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu19)
                Bass.ChannelSetPosition(Sounds.mu19, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu19
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(3)
            ElseIf Ticks > 30 Then
                If Ticks Mod 8 = 0 Then
                    STG.Add(New Bullet(BulletType.滴弹, BulletColor.天蓝, 64 + Rnd() * 16 - 8, 0, 6, 180, 0) With {.Tag = CStr(Ticks), .Act = AddressOf .B15S3B1})
                    STG.Add(New Bullet(BulletType.滴弹, BulletColor.天蓝, 320 + Rnd() * 16 - 8, 0, 6, 180, 0) With {.Tag = CStr(-Ticks), .Act = AddressOf .B15S3B1})
                    STG.Add(New Bullet(BulletType.滴弹, BulletColor.天蓝, 150 + Rnd() * 16 - 8, 0, 6, 180, 0) With {.Tag = "x1", .Act = AddressOf .B15S3B1})
                    STG.Add(New Bullet(BulletType.滴弹, BulletColor.天蓝, 235 + Rnd() * 16 - 8, 0, 6, 180, 0) With {.Tag = "x2", .Act = AddressOf .B15S3B1})
                End If
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu19))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).DropItem("000000000011111111116")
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "风口「一飞冲天」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                Dim t As Integer = Ticks Mod 300
                If t > 60 AndAlso t Mod 5 = 0 Then
                    With Owner
                        For i = 0 To 1
                            STG.Add(New Bullet(BulletType.滴弹, BulletColor.品红, .X, .Y, 1.5 + i / 10, t * 2, 0))
                            STG.Add(New Bullet(BulletType.滴弹, BulletColor.品红, .X, .Y, 1.5 + i / 10, -t * 2, 0))
                            STG.Add(New Bullet(BulletType.炎弹, 1, .X, .Y, 2.5 + i / 10, t * 2, 0))
                            STG.Add(New Bullet(BulletType.炎弹, 1, .X, .Y, 2.5 + i / 10, -t * 2, 0))
                        Next
                    End With
                ElseIf t = 30 Then
                    Owner.DefaultMove(30)
                End If
            End If
        Else
            With Owner
                If Ticks = 0 Then
                    .IsEnabled = True
                    .Wings(0).IsEnabled = True
                    .MoveTo(192, 224, 30)
                    ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                    ResourcePack.Sounds.PlayMusic(Sounds.mu20)
                    Bass.ChannelSetPosition(Sounds.mu20, Bass.ChannelGetPosition(Sounds.mu15))
                    ResourcePack.Sounds.CurrentMusic = Sounds.mu20
                    StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                    StageEx.BG.RC_SpellBack.Fill = Textures.st07s(4)
                    .Defence = 0.95
                ElseIf Ticks = 30 Then
                    With Owner
                        STG.Add(New Bullet.Laser(BulletColor.红, .X - 128, .Y + 64, 180, 32, 500, 120) With {.Act = AddressOf .B15S4B1})
                        STG.Add(New Bullet.Laser(BulletColor.红, .X + 128, .Y + 64, 180, 32, 500, 120) With {.Act = AddressOf .B15S4B1})
                        STG.Add(New Bullet.Laser(BulletColor.红, .X - 96, .Y - 64, 180, 32, 500, 120) With {.Act = AddressOf .B15S4B1})
                        STG.Add(New Bullet.Laser(BulletColor.红, .X + 96, .Y - 64, 180, 32, 500, 120) With {.Act = AddressOf .B15S4B1})
                    End With
                ElseIf Ticks = 90 Then
                    .MoveTo(192, 100, 30)
                ElseIf Ticks = 250 Then
                    .Defence = 0
                ElseIf Ticks = 500 Then
                    With Owner
                        STG.Add(New Bullet.Laser(BulletColor.红, .X - 128, .Y + 64, 180, 32, 500, 120) With {.Breakable = False, .Tag = "1", .Act = AddressOf .B15S4B2})
                        STG.Add(New Bullet.Laser(BulletColor.红, .X + 128, .Y + 64, 180, 32, 500, 120) With {.Breakable = False, .Act = AddressOf .B15S4B2})
                        STG.Add(New Bullet.Laser(BulletColor.红, .X - 96, .Y - 64, 180, 32, 500, 120) With {.Breakable = False, .Act = AddressOf .B15S4B2})
                        STG.Add(New Bullet.Laser(BulletColor.红, .X + 96, .Y - 64, 180, 32, 500, 120) With {.Breakable = False, .Tag = "1", .Act = AddressOf .B15S4B2})
                    End With
                End If
                If Ticks >= 120 AndAlso Ticks < 240 Then
                    If Ticks Mod 5 = 0 Then
                        Preset1(.X - 128, .Y + 64, Ticks - 120)
                        Preset1(.X + 128, .Y + 64, Ticks - 120)
                        Preset1(.X - 96, .Y - 64, Ticks - 120)
                        Preset1(.X + 96, .Y - 64, Ticks - 120)
                    End If
                ElseIf Ticks >= 240 Then
                    If Ticks Mod 5 = 0 Then
                        Preset2(.X - 128, .Y + 64, 180 + 7.5 * Sin((Ticks - 240) / 30))
                        Preset2(.X + 128, .Y + 64, 180 - 7.5 * Sin((Ticks - 240) / 30))
                        Preset2(.X - 96, .Y - 64, 180 - 7.5 * Sin((Ticks - 240) / 30))
                        Preset2(.X + 96, .Y - 64, 180 + 7.5 * Sin((Ticks - 240) / 30))
                    End If
                    If Ticks Mod 50 = 0 AndAlso Ticks > 360 Then
                        For i = -45 To 45 Step 45
                            STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 2, i) With {.Act = AddressOf .CusTexture2})
                        Next
                    End If
                End If
            End With

        End If
    End Sub
    Private Sub Preset1(x As Double, y As Double, Direction As Double)
        STG.Add(New Bullet(BulletType.鳞弹, BulletColor.蓝, x, y, 4, Direction, 0))
        STG.Add(New Bullet(BulletType.鳞弹, BulletColor.蓝, x, y, 4, -Direction, 0))
    End Sub
    Private Sub Preset2(x As Double, y As Double, Direction As Double)
        STG.Add(New Bullet(BulletType.鳞弹, BulletColor.蓝, x, y, 4, Direction, 0))
        STG.Add(New Bullet(BulletType.鳞弹, BulletColor.蓝, x, y, 4, Direction + 60, 0))
        STG.Add(New Bullet(BulletType.鳞弹, BulletColor.蓝, x, y, 4, Direction - 60, 0))
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu20))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).MoveTo(128, 128, 30)
            Owner.MoveTo(256, 128, 30)
            For Each b In STG.SearchBullet
                If Not b.Breakable Then
                    b.Break(True, True)
                End If
            Next
            Owner.Wings(0).DropItem("000000000011111111116")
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111117"
        SpellName = "异器「聚宝盆」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks > 60 Then
                If Ticks Mod 300 = 90 Then
                    With Owner.Wings(0)
                        Dim r As Double = Rnd() * 10
                        For i = 0 To 350 Step 10
                            STG.Add(New Bullet(BulletType.箭头, 6, .X, .Y, 2, i + r, 0) With {.Act = AddressOf .B15S5B1})
                        Next
                    End With
                ElseIf Ticks Mod 300 = 120 Then
                    With Owner
                        Dim r As Double = Rnd() * 10
                        For i = 0 To 350 Step 10
                            STG.Add(New Bullet(BulletType.箭头, 6, .X, .Y, 2, i + r, 0) With {.Act = AddressOf .B15S5B1})
                        Next
                    End With
                ElseIf Ticks Mod 300 = 200 Then
                    Owner.Wings(0).DefaultMove(60)
                    Owner.DefaultMove(60)
                End If
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(192, 448, 30)
                Owner.Wings(0).MoveTo(32, 64, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu21)
                Bass.ChannelSetPosition(Sounds.mu21, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu21
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(5)
            ElseIf Ticks >= 60 Then
                With Owner.Wings(0)
                    If Ticks Mod 8 = 0 Then
                        STG.Add(New Bullet(BulletType.光玉, 6, .X + Rnd() * 128 - 64, 16, 2, 180, 0) With {.Tag = "1"})
                    End If
                    If Ticks Mod 320 = 60 Then
                        .MoveTo(352, 64, 160)
                    ElseIf Ticks Mod 320 = 220 Then
                        .MoveTo(32, 64, 160)
                    End If
                End With
                With Owner
                    If Ticks Mod 100 = 0 Then
                        .MoveTo(64 + Rnd() * 256, 448, 100)
                    End If
                    For Each b In STG.SearchBullet("1")
                        If .GetDistance(b) <= 64 AndAlso b.IsEnabled Then
                            STG.Add(New Bullet(BulletType.中玉, 0, b.X, b.Y, 0) With {.Act = AddressOf .B15S5B2})
                            b.Break(False)
                        End If
                    Next
                End With
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu21))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).MoveTo(128, 128, 30)
            Owner.MoveTo(256, 128, 30)
            Owner.Wings(0).DropItem("000000000011111111116")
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "错觉「触底反弹」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks >= 60 Then
                Dim t = (Ticks - 60) Mod 400
                Dim w As Integer = Ticks \ 400
                If w > 5 Then
                    w = 5
                End If
                If t >= 0 AndAlso t <= 36 + w * 12 Then
                    With Owner
                        If t Mod 12 = 0 Then
                            For i = 0 To 352 Step 8
                                STG.Add(New Bullet(BulletType.小玉, BulletColor.黄, .X, .Y, 1.5, i + t / 3, 0))
                            Next
                        End If
                    End With
                ElseIf t >= 204 AndAlso t <= 240 + w * 12 Then
                    With Owner.Wings(0)
                        If t Mod 12 = 0 Then
                            For i = 0 To 352 Step 8
                                STG.Add(New Bullet(BulletType.小玉, BulletColor.天蓝, .X, .Y, 1.5, i + t / 3, 0))
                            Next
                        End If
                    End With
                End If
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.Wings(0).MoveTo(128, 128, 30)
                Owner.MoveTo(256, 128, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu22)
                Bass.ChannelSetPosition(Sounds.mu22, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu22
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(6)
            ElseIf Ticks > 30 Then
                If Ticks Mod 12 = 0 Then
                    STG.Add(New Bullet(BulletType.椭弹, 5, ((Ticks * 2) Mod 384) + Rnd() * 32 - 16, 0, 2, 180, 0) With {.Act = AddressOf .B15S6B1})
                    STG.Add(New Bullet(BulletType.椭弹, 5, 384 - (((Ticks * 2) Mod 384) + Rnd() * 32 - 16), 0, 2, 180, 0) With {.Act = AddressOf .B15S6B1})
                End If
                If Ticks Mod 180 = 0 Then
                    With Owner
                        For i = 0 To 350 Step 20
                            STG.Add(New Bullet(BulletType.小星弹, BulletColor.红, .X, .Y, 1.5, i))
                        Next
                    End With
                ElseIf Ticks Mod 180 = 90 Then
                    With Owner.Wings(0)
                        For i = 0 To 350 Step 20
                            STG.Add(New Bullet(BulletType.小星弹, BulletColor.绿, .X, .Y, 1.5, i))
                        Next
                    End With
                End If
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu22))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).MoveTo(256, 128, 30)
            Owner.MoveTo(128, 128, 30)
            Owner.Wings(0).DropItem("000000000011111111116")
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
        UsualTime = 3000
        SpellHP = 3600
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111117"
        SpellName = "膨胀「金圆券」"
        Illustration = Textures.illustrations(7)(12)
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Not AtSpell Then
            If Ticks >= 60 Then
                Dim t As Integer = (Ticks - 60) Mod 300
                If t >= 30 AndAlso t < 75 AndAlso t Mod 4 = 0 Then
                    With Owner
                        For i = 0 To 315 Step 45
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.橙, .X, .Y, 2.5, i + t, 0))
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.黄, .X, .Y, 2.25, i + t, 0))
                        Next
                    End With
                ElseIf t >= 75 AndAlso t < 120 AndAlso t Mod 4 = 0 Then
                    With Owner
                        For i = 0 To 315 Step 45
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.橙, .X, .Y, 2.5, i - t + 100, 0))
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.黄, .X, .Y, 2.25, i - t + 100, 0))
                        Next
                    End With
                ElseIf t >= 180 AndAlso t < 225 AndAlso t Mod 4 = 0 Then
                    With Owner.Wings(0)
                        For i = 0 To 315 Step 45
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.蓝, .X, .Y, 2.5, i + t, 0))
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.天蓝, .X, .Y, 2.25, i + t, 0))
                        Next
                    End With
                ElseIf t >= 225 AndAlso t < 270 AndAlso t Mod 4 = 0 Then
                    With Owner.Wings(0)
                        For i = 0 To 315 Step 45
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.蓝, .X, .Y, 2.5, i - t + 90, 0))
                            STG.Add(New Bullet(BulletType.苦无, BulletColor.天蓝, .X, .Y, 2.25, i - t + 90, 0))
                        Next
                    End With
                End If
            End If
        Else
            If Ticks = 0 Then
                Owner.IsEnabled = True
                Owner.Wings(0).IsEnabled = True
                Owner.MoveTo(192, 96, 30)
                Owner.Wings(0).MoveTo(192, 160, 30)
                ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
                ResourcePack.Sounds.PlayMusic(Sounds.mu23)
                Bass.ChannelSetPosition(Sounds.mu23, Bass.ChannelGetPosition(Sounds.mu15))
                ResourcePack.Sounds.CurrentMusic = Sounds.mu23
                StageEx.BG.CV_Spell.Visibility = Visibility.Visible
                StageEx.BG.RC_SpellBack.Fill = Textures.st07s(7)
            ElseIf Ticks > 30 Then
                If Ticks Mod 60 = 0 Then
                    With Owner.Wings(0)
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.点弹, BulletColor.白, .X, .Y, 1, i))
                        Next
                    End With
                End If
                If Ticks Mod 300 = 60 Then
                    With Owner
                        STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, .GetDistance(STG.Player) / 90) With {.Act = AddressOf .B15S7B1})
                    End With
                End If
            End If
        End If
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu23))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.MoveTo(192, -129, 30)
            Owner.Wings(0).MoveTo(192, 128, 30)
            Owner.Wings(0).DropItem("000000000011111111116")
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S8
    Inherits SpellCard
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Time
        SpellHP = 999999
        SpellTime = 3000
        Score = 8000000
        HaveUsual = True
        Items = "000000000011111111114"
        SpellName = "破灭「空中飞人」"
        Illustration = Textures.illustrations(7)(12)
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()
        If Ticks = 0 Then
            Owner.Wings(0).IsEnabled = False
            Owner.Wings(0).Opacity = 0.25
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu24)
            Bass.ChannelSetPosition(Sounds.mu24, Bass.ChannelGetPosition(Sounds.mu15))
            ResourcePack.Sounds.CurrentMusic = Sounds.mu24
            StageEx.BG.CV_Spell.Visibility = Visibility.Visible
            StageEx.BG.RC_SpellBack.Fill = Textures.st07s(8)
        ElseIf Ticks = 59 Then
            Owner.Wings(0).Direction = 180
            Owner.Wings(0).Speed = 0
        ElseIf Ticks >= 60 AndAlso Ticks < 800 Then
            If Ticks Mod 15 = 0 Then
                Preset1(Sin((Ticks * 2) / 180 * PI) * 45, BulletColor.品红)
            End If
            Owner.Wings(0).Speed += 0.004
            Owner.Wings(0).X += Owner.Wings(0).Speed * Sin(Owner.Wings(0).Direction / 180 * PI)
            Owner.Wings(0).Y -= Owner.Wings(0).Speed * Cos(Owner.Wings(0).Direction / 180 * PI)
        ElseIf Ticks = 800 Then
            Owner.Wings(0).MoveToCenter(20)
        ElseIf Ticks = 830 Then
            Owner.Wings(0).Direction = 180
            Owner.Wings(0).Speed = 0
            For Each b In STG.SearchBullet()
                b.Break(False)
            Next
        ElseIf Ticks >= 830 AndAlso Ticks < 1600 Then
            If Ticks Mod 15 = 0 Then
                Preset1(Sin((Ticks * 2) / 180 * PI) * 45, BulletColor.品红)
                Preset1(Sin((Ticks * 2 + 180) / 180 * PI) * 45, BulletColor.绿)
            End If
            Owner.Wings(0).Speed += 0.004
            Owner.Wings(0).X += Owner.Wings(0).Speed * Sin(Owner.Wings(0).Direction / 180 * PI)
            Owner.Wings(0).Y -= Owner.Wings(0).Speed * Cos(Owner.Wings(0).Direction / 180 * PI)
        ElseIf Ticks = 1600 Then
            Owner.Wings(0).MoveToCenter(20)
        ElseIf Ticks = 1630 Then
            Owner.Wings(0).Direction = 180
            Owner.Wings(0).Speed = 0
            For Each b In STG.SearchBullet()
                b.Break(False)
            Next
        ElseIf Ticks >= 1630 AndAlso Ticks < 2400 Then
            If Ticks Mod 15 = 0 Then
                Preset1(Sin((Ticks * 2) / 180 * PI) * 45, BulletColor.品红)
                Preset1(Sin((Ticks * 2 + 120) / 180 * PI) * 45, BulletColor.绿)
                Preset1(Sin((Ticks * 2 + 240) / 180 * PI) * 45, BulletColor.橙)
            End If
            Owner.Wings(0).Speed += 0.004
            Owner.Wings(0).X += Owner.Wings(0).Speed * Sin(Owner.Wings(0).Direction / 180 * PI)
            Owner.Wings(0).Y -= Owner.Wings(0).Speed * Cos(Owner.Wings(0).Direction / 180 * PI)
        ElseIf Ticks = 2400 Then
            Owner.Wings(0).MoveToCenter(20)
        ElseIf Ticks = 2430 Then
            Owner.Wings(0).Direction = 180
            Owner.Wings(0).Speed = 0
            For Each b In STG.SearchBullet()
                b.Break(False)
            Next
        ElseIf Ticks > 2430 Then
            If Ticks Mod 15 = 0 Then
                Preset1(Sin((Ticks * 2) / 180 * PI) * 45, BulletColor.品红)
                Preset1(Sin((Ticks * 2 + 90) / 180 * PI) * 45, BulletColor.绿)
                Preset1(Sin((Ticks * 2 + 180) / 180 * PI) * 45, BulletColor.橙)
                Preset1(Sin((Ticks * 2 + 270) / 180 * PI) * 45, BulletColor.天蓝)
            End If
            Owner.Wings(0).Speed += 0.005
            Owner.Wings(0).X += Owner.Wings(0).Speed * Sin(Owner.Wings(0).Direction / 180 * PI)
            Owner.Wings(0).Y -= Owner.Wings(0).Speed * Cos(Owner.Wings(0).Direction / 180 * PI)
        End If
        If Owner.Wings(0).Y >= 512 Then
            Owner.Wings(0).Y = -64
            Owner.Wings(0).X = 64 + Rnd() * 256
        End If
    End Sub
    Private Sub Preset1(Direction As Double, c As BulletColor)
        With Owner.Wings(0)
            STG.Add(New Bullet(BulletType.米弹, c, .X, .Y, 2, Direction, 0) With {.Act = AddressOf .B15S8B1})
        End With
    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu15)
            Bass.ChannelSetPosition(Sounds.mu15, Bass.ChannelGetPosition(Sounds.mu24))
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).MoveTo(256, 128, 30)
            Owner.MoveTo(128, 128, 30)
            Owner.Wings(0).Opacity = 1
            Owner.Wings(0).DropItem("000000000011111111116")
        End If
        Return MyBase.Break()
    End Function
End Class
Public Class B15S9
    Inherits SpellCard
    Private cleared(2) As Boolean
    Public Sub New(owner As Enemy.Boss)
        MyBase.New(owner)
        Type = SpellType.Life
        SpellHP = 16000
        SpellTime = 7200
        Score = 10000000
        StageCount = 4
        StagePercent = {0.25, 0.5, 0.75, 1}
        HaveUsual = False
        Items = "000000000011111111117"
        SpellName = "「最凶最恶的二人」"
        Illustration = Textures.illustrations(7)(12)
        For i = 0 To 2
            cleared(i) = False
        Next
        NoBomb = True
    End Sub
    Public Overrides Sub Render()
        MyBase.Render()

        If Ticks = 0 Then
            Owner.IsEnabled = True
            Owner.Wings(0).IsEnabled = True
            Owner.Wings(0).MoveTo(256, 128, 30)
            Owner.MoveTo(128, 128, 30)
            StageEx.BG.CV_Spell.Visibility = Visibility.Visible
            StageEx.BG.RC_SpellBack.Fill = Textures.st07s(9)
        ElseIf Ticks > 30 Then
            If Owner.HP > 12000 AndAlso Owner.Wings(0).HP > 12000 Then
                If Ticks Mod 120 = 0 Then
                    With Owner
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                ElseIf Ticks Mod 120 = 60 Then
                    With Owner.Wings(0)
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 1, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                End If
            ElseIf Owner.HP > 8000 AndAlso Owner.Wings(0).HP > 8000 Then
                If Not cleared(0) Then
                    cleared(0) = True
                End If
                If Ticks Mod 120 = 0 Then
                    With Owner
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                ElseIf Ticks Mod 120 = 60 Then
                    With Owner.Wings(0)
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 1, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                End If
                If Ticks Mod 320 = 160 Then
                    For i = 0 To 448 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, 0, i, 1, 90, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 0 Then
                    For i = 32 To 416 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, 384, i, 1, 270, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                End If
            ElseIf Owner.HP > 4000 AndAlso Owner.Wings(0).HP > 4000 Then
                If Not cleared(1) Then
                    cleared(1) = True
                End If
                If Ticks Mod 120 = 0 Then
                    With Owner
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                ElseIf Ticks Mod 120 = 60 Then
                    With Owner.Wings(0)
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 1, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                End If
                If Ticks Mod 320 = 160 Then
                    For i = 0 To 448 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, 0, i, 1, 90, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 0 Then
                    For i = 32 To 416 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, 384, i, 1, 270, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 80 Then
                    For i = 0 To 384 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, i, 0, 1, 180, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 240 Then
                    For i = 0 To 384 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, i, 448, 1, 0, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                End If
            Else
                If Not cleared(2) Then
                    cleared(2) = True
                End If
                If Ticks Mod 120 = 0 Then
                    With Owner
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                ElseIf Ticks Mod 120 = 60 Then
                    With Owner.Wings(0)
                        For i = 0 To 345 Step 15
                            STG.Add(New Bullet(BulletType.大玉, 1, .X, .Y, 1, i) With {.Act = AddressOf .B15S9B1})
                        Next
                    End With
                End If
                If Ticks Mod 320 = 160 Then
                    For i = 0 To 448 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, 0, i, 1, 90, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 0 Then
                    For i = 32 To 416 Step 64
                        STG.Add(New Bullet(BulletType.大玉, 1, 384, i, 1, 270, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 80 Then
                    For i = 0 To 384 Step 48
                        STG.Add(New Bullet(BulletType.大玉, 0, i, 0, 1, 180, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                ElseIf Ticks Mod 320 = 240 Then
                    For i = 24 To 360 Step 48
                        STG.Add(New Bullet(BulletType.大玉, 0, i, 448, 1, 0, 0) With {.Act = AddressOf .B15S9B1})
                    Next
                End If
                If Ticks Mod 10 = 0 Then
                    STG.Add(New Bullet(BulletType.大玉, 0, 192, 128, 1, Ticks, 0) With {.Act = AddressOf .B15S9B1})
                    STG.Add(New Bullet(BulletType.大玉, 1, 192, 128, 1, Ticks + 180, 0) With {.Act = AddressOf .B15S9B1})
                End If
            End If
        End If

    End Sub
    Public Overrides Function Break() As Boolean
        If AtSpell Then
            StageEx.BG.CV_Spell.Visibility = Visibility.Hidden
            Owner.Wings(0).DropItem("000000000011111111116")
            Dim s() As String
            If STG.Player.PlayerType = PlayerType.灵梦 Then
                Texts.dialog0703a.ReadLine()
                s = Texts.dialog0602a.ReadLine().Split(",")
                STG.DialogArea.LoadPlayer(Textures.illustrations(s(0)))
                STG.DialogArea.LoadEnemy(Textures.illustrations(s(1)))
                STG.DialogArea.LoadDialog(Texts.dialog0602a)
                STG.DialogArea.Show()
            Else
                Texts.dialog0703b.ReadLine()
                s = Texts.dialog0602b.ReadLine().Split(",")
                STG.DialogArea.LoadPlayer(Textures.illustrations(s(0)))
                STG.DialogArea.LoadEnemy(Textures.illustrations(s(1)))
                STG.DialogArea.LoadDialog(Texts.dialog0602b)
                STG.DialogArea.Show()
            End If
            StageEx.finished = True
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
    <Extension>
    Sub CusTexture1(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(0, Int(Rnd() * 4))
            End If
        End With
    End Sub
    <Extension>
    Sub CusTexture2(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(1, Int(Rnd() * 4))
            End If
        End With
    End Sub
    <Extension>
    Sub CusTexture3(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(2, Int(Rnd() * 4))
            End If
        End With
    End Sub
    <Extension>
    Sub CusTexture4(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(3, Int(Rnd() * 4))
            End If
        End With
    End Sub
    <Extension>
    Sub CusTexture5(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(4, Int(Rnd() * 4))
            End If
        End With
    End Sub
    <Extension>
    Sub B15S0B1(e As Bullet.Laser)
        With e
            If .Ticks >= 60 AndAlso .Ticks < 180 Then
                If .BulletColor = BulletColor.天蓝 Then
                    .Direction -= 1.5
                Else
                    .Direction += 1.5
                End If
            ElseIf .Ticks >= 180 AndAlso .Ticks < 240 Then
                If .BulletColor = BulletColor.天蓝 Then
                    .Direction -= 1
                Else
                    .Direction += 1
                End If
            ElseIf .Ticks >= 240 AndAlso .Ticks < 300 Then
                If .BulletColor = BulletColor.天蓝 Then
                    .Direction -= 0.5
                Else
                    .Direction += 0.5
                End If
            End If
        End With
    End Sub
    <Extension>
    Sub B15S0B2(e As Bullet)
        With e
            If .Ticks = 11 AndAlso .BulletColor = 0 Then
                .Background = Textures.cusbullet(3, Int(Rnd() * 4))
            End If
            If .Ticks >= 30 AndAlso .Ticks < 60 Then
                .Direction += 1
            ElseIf .Ticks >= 60 AndAlso .Ticks < 120 Then
                .Direction -= 1
            ElseIf .Ticks >= 120 AndAlso .Ticks < 150 Then
                .Direction += 1
            End If
        End With
    End Sub
    <Extension>
    Sub B15S1B1(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(1, Int(Rnd() * 4))
            ElseIf .Ticks > 100 AndAlso .Ticks <= 140 Then
                .Speed += 0.03
            End If
        End With
    End Sub
    <Extension>
    Sub B15S2B1(e As Bullet)
        With e
            If (.X <= 0 OrElse .X >= 384 OrElse .Y <= 0 OrElse .Y >= 448) AndAlso .Tag = "1" Then
                For i = -60 To 60 Step 60
                    STG.Add(New Bullet(BulletType.大玉, 0, .X, .Y, 2, i) With {.Act = AddressOf .B15S2B2, .Tag = Int(Rnd() * 360)})
                Next
                .Tag = ""
            End If
        End With
    End Sub
    <Extension>
    Sub B15S2B2(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(0, Int(Rnd() * 4))
            ElseIf .Ticks Mod 5 = 0 Then
                STG.Add(New Bullet(BulletType.米弹, BulletColor.天蓝, .X, .Y, 1, .Ticks * 3 + Val(.Tag), 0))
            End If
        End With
    End Sub
    <Extension>
    Sub B15S3B1(e As Bullet)
        With e
            If .Y >= 288 Then
                If .Tag = "x1" Then
                    .Speed = 1
                    .Background = Textures.cusbullet(3, 0)
                    .TurnTo(STG.Player)
                ElseIf .Tag = "x2" Then
                    .Speed = 1
                    .Background = Textures.cusbullet(3, 1)
                    .TurnTo(STG.Player)
                Else
                    .Speed = 1
                    .Background = Textures.cusbullet(4, 1)
                    .Direction = Val(.Tag)
                End If
                .Act = Nothing
            End If
        End With
    End Sub
    <Extension>
    Sub B15S4B1(e As Bullet)
        With e
            If .Ticks > 60 AndAlso .Ticks <= 90 Then
                .Y -= 4.1333333333333329
            End If
        End With
    End Sub
    <Extension>
    Sub B15S4B2(e As Bullet)
        With e
            If .Tag = "1" Then
                .Direction = 180 + 7.5 * Sin((.Ticks - 60) / 30)
            Else
                .Direction = 180 - 7.5 * Sin((.Ticks - 60) / 30)
            End If
        End With
    End Sub
    <Extension>
    Sub B15S5B1(e As Bullet)
        With e
            If .Ticks = 120 Then
                .Speed = 0
            ElseIf .Ticks = 180 Then
                For i = 0 To 300 Step 60
                    STG.Add(New Bullet(BulletType.菌弹, BulletColor.深蓝, .X, .Y, 1, i))
                Next
                .Break(False)
            End If
        End With
    End Sub
    <Extension>
    Sub B15S5B2(e As Bullet)
        With e
            If .Ticks = 11 Then
                .Background = Textures.cusbullet(4, Int(Rnd() * 4))
            ElseIf .Ticks >= 30 AndAlso .Ticks < 70 Then
                .Speed += 0.05
            End If
        End With
    End Sub
    <Extension>
    Sub B15S6B1(e As Bullet)
        With e
            If .Y >= 440 Then
                STG.Add(New Bullet.Laser(BulletColor.红, .X, .Y + 32, 0, 16, 64, 256) With {.Act = AddressOf .B15S6B2})
                .Break(False)
            End If
        End With
    End Sub
    <Extension>
    Sub B15S6B2(e As Bullet)
        With e
            .Y -= 3
        End With
    End Sub
    <Extension>
    Sub B15S7B1(e As Bullet)
        With e
            If .Ticks = 90 Then
                .Speed = 0
            ElseIf .Ticks = 120 Then
                .SetSize(.Width + 24, .Height + 24, .HitboxSize + 12)
                For i = 0 To 315 Step 45
                    Dim d As Double = .Direction + i
                    For j = 1 To 2 Step 0.5
                        STG.Add(New Bullet(BulletType.星弹, 0, .HitboxSize * Sin(d / 180 * PI) + .X, .HitboxSize * Cos(d / 180 * PI) + .Y, j, d + 90, 0) With {.Act = AddressOf .CusTexture3})
                    Next
                Next
            ElseIf .Ticks = 150 Then
                .SetSize(.Width + 24, .Height + 24, .HitboxSize + 12)
                For i = 0 To 315 Step 45
                    Dim d As Double = .Direction + i + 22.5
                    For j = 1 To 2 Step 0.5
                        STG.Add(New Bullet(BulletType.星弹, 0, .HitboxSize * Sin(d / 180 * PI) + .X, .HitboxSize * Cos(d / 180 * PI) + .Y, j, d - 90, 0) With {.Act = AddressOf .CusTexture3})
                    Next
                Next
            ElseIf .Ticks = 180 Then
                .SetSize(.Width + 24, .Height + 24, .HitboxSize + 12)
                For i = 0 To 315 Step 45
                    Dim d As Double = .Direction + i
                    For j = 1 To 2 Step 0.5
                        STG.Add(New Bullet(BulletType.星弹, 0, .HitboxSize * Sin(d / 180 * PI) + .X, .HitboxSize * Cos(d / 180 * PI) + .Y, j, d + 90, 0) With {.Act = AddressOf .CusTexture3})
                    Next
                Next
            ElseIf .Ticks = 210 Then
                .Break(False)
            End If
        End With
    End Sub
    <Extension>
    Sub B15S8B1(e As Bullet)
        With e
            If .Y <= 8 Then
                STG.Add(New Bullet(BulletType.小玉, .BulletColor, .X, 9, 1, 180 - .Direction, 0) With {.Act = AddressOf .B15S8B2, .Tag = "0"})
                .Clear()
            ElseIf .X <= 8 Then
                STG.Add(New Bullet(BulletType.小玉, .BulletColor, 9, .Y, 1, 360 - .Direction, 0) With {.Act = AddressOf .B15S8B2, .Tag = "0"})
                .Clear()
            ElseIf .X >= 376 Then
                STG.Add(New Bullet(BulletType.小玉, .BulletColor, 375, .Y, 1, 360 - .Direction, 0) With {.Act = AddressOf .B15S8B2, .Tag = "0"})
                .Clear()
            End If
        End With
    End Sub
    <Extension>
    Sub B15S8B2(e As Bullet)
        With e
            Dim v1 = New Vector(.Speed * Sin(.Direction / 180 * PI), - .Speed * Cos(.Direction / 180 * PI) + 0.025)
            .Speed = v1.Length
            .TurnTo(.X + v1.X, .Y + v1.Y)
            If .X <= 8 Then
                .Direction = 360 - .Direction
                .Speed /= 1.5
                .X = 9
            ElseIf .X >= 376 Then
                .Direction = 360 - .Direction
                .Speed /= 1.5
                .X = 375
            ElseIf .Y <= 8 Then
                .Direction = 180 - .Direction
                .Speed /= 1.5
                .Y = 9
            ElseIf .Y >= 440 AndAlso .Tag = "0" Then
                .Direction = 180 - .Direction
                .Speed /= 1.5
                .Tag = "1"
                .Y = 439
            End If
        End With
    End Sub
    <Extension>
    Sub B15S9B1(e As Bullet)
        With e
            If .HitboxSize > 2 Then
                If .GetDistance(STG.Player) <= 128 + .HitboxSize Then
                    .SetSize(.Width - 0.2, .Height - 0.2, .HitboxSize - 0.1)
                End If
            End If
        End With
    End Sub
End Module
