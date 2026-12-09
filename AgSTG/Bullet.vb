Imports System.Drawing.Drawing2D
Imports System.Math
Imports ResourcePack
''' <summary>
''' 表示敌机子弹
''' </summary>
Public Class Bullet
    Inherits GameObject
    ''' <summary>
    ''' 获取或设置子弹种类
    ''' </summary>
    ''' <returns></returns>
    Public Property BulletType As Byte
        Set(value As Byte)
            _bullettype = value
            If Ticks > 11 Then
                InitAppearance()
                Background = Textures.bullet(BulletType, BulletColor)
            End If
        End Set
        Get
            Return _bullettype
        End Get
    End Property
    Private _bullettype As Byte
    ''' <summary>
    ''' 获取或设置子弹颜色
    ''' </summary>
    ''' <returns></returns>
    Public Property BulletColor As Byte
        Set(value As Byte)
            _bulletcolor = value
            If Ticks > 11 Then
                InitAppearance()
                Background = Textures.bullet(BulletType, BulletColor)
            End If
        End Set
        Get
            Return _bulletcolor
        End Get
    End Property
    Private _bulletcolor As Byte
    ''' <summary>
    ''' 获取或设置子弹速度
    ''' </summary>
    ''' <returns></returns>
    Public Property Speed As Double
    ''' <summary>
    ''' 获取或设置子弹方向，单位：角度
    ''' 以向上为0度，顺时针递增
    ''' </summary>
    ''' <returns></returns>
    Public Property Direction As Double
    ''' <summary>
    ''' 获取或设置子弹生成时播放的音效
    ''' 默认为“tan00.wav”
    ''' </summary>
    ''' <returns></returns>
    Public Property SoundEffect As Integer = Sounds.tan00
    ''' <summary>
    ''' 获取或设置这个子弹是否已经擦弹过了
    ''' </summary>
    ''' <returns></returns>
    Public Property Grazed As Boolean = False
    ''' <summary>
    ''' 获取或设置这个子弹是否可被正常途径消弹
    ''' </summary>
    ''' <returns></returns>
    Public Property Breakable As Boolean = True
    ''' <summary>
    ''' 控制子弹行为的方法
    ''' 可在创建时使用with语句添加
    ''' </summary>
    Public Act As Action
    Private FadeOutFrame As Byte
    ''' <summary>
    ''' 获取或设置子弹的消弹倒计时
    ''' </summary>
    ''' <returns></returns>
    Public Property BreakCountDown As Integer = -1

    ''' <summary>
    ''' 创建新的子弹
    ''' </summary>
    ''' <param name="BulletType">子弹种类</param>
    ''' <param name="BulletColor">子弹颜色</param>
    ''' <param name="X">初始X坐标</param>
    ''' <param name="Y">初始Y坐标</param>
    ''' <param name="Speed">子弹速度</param>
    ''' <param name="Direction">子弹方向</param>
    ''' <param name="Delta">随机附加的方向偏移量，默认为0</param>
    Public Sub New(BulletType As BulletType, BulletColor As BulletColor, X As Double, Y As Double, Speed As Double, Direction As Double, Delta As Double)
        MyBase.New(ObjectType.Bullet, X, Y)
        Me.BulletType = BulletType
        Me.BulletColor = BulletColor
        Me.Speed = Speed
        Me.Direction = Direction + Delta * Rnd() - Delta / 2
        InitAppearance()
        IsEnabled = False
    End Sub
    ''' <summary>
    ''' 创建一个自机狙子弹
    ''' </summary>
    ''' <param name="BulletType"></param>
    ''' <param name="BulletColor"></param>
    ''' <param name="X"></param>
    ''' <param name="Y"></param>
    ''' <param name="Speed"></param>
    ''' <param name="Delta"></param>
    Public Sub New(BulletType As BulletType, BulletColor As BulletColor, X As Double, Y As Double, Speed As Double, Optional Delta As Double = 0)
        MyBase.New(ObjectType.Bullet, X, Y)
        Dim zerovec As New Vector(0, -1)
        Me.BulletType = BulletType
        Me.BulletColor = BulletColor
        Direction = Vector.AngleBetween(zerovec, New Vector(STG.Player.X - Me.X, STG.Player.Y - Me.Y)) + Delta
        Me.Speed = Speed
        InitAppearance()
        IsEnabled = False
    End Sub
    Private Sub InitAppearance()
        Select Case BulletType
            Case 0
                Exit Select
            Case 1, 2, 3, 7
                SetSize(16, 16, 6)
                Exit Select
            Case 4, 5, 6, 8, 9, 10, 14
                SetSize(16, 16, 3)
                Exit Select
            Case 33, 35, 37, 40
                SetSize(32, 32, 6)
                Exit Select
            Case 34, 38
                SetSize(32, 32, 8)
                Exit Select
            Case 36, 39
                SetSize(32, 32, 2)
                Exit Select
            Case 11, 12, 13
                SetSize(8, 8, 2)
                Exit Select
            Case 41
                SetSize(64, 64, 14)
                Exit Select
            Case 65
                SetSize(64, 64, 20)
                Exit Select
            Case 66
                SetSize(32, 32, 6)
                Exit Select
        End Select
        If BulletType <= 32 Then
            Background = Textures.bulletin(BulletColor)
        ElseIf BulletType <= 64 Then
            If BulletColor <= 5 Then
                Background = Textures.bulletin(BulletColor * 2)
            Else
                Background = Textures.bulletin(BulletColor * 2 + 1)
            End If
        Else
            If BulletColor = 0 Then
                Background = Textures.bulletin(1)
            ElseIf BulletColor = 1 Then
                Background = Textures.bulletin(6)
            ElseIf BulletColor = 2 Then
                Background = Textures.bulletin(9)
            ElseIf BulletColor = 3 Then
                Background = Textures.bulletin(14)
            End If
        End If
        Panel.SetZIndex(Me, 1)
    End Sub
    Public Overrides Sub Render()
        If Ticks <= 10 Then
            If Ticks = 1 Then
                If SoundEffect <> -1 Then
                    Sounds.PlaySound(SoundEffect, 0.2)
                End If
            End If
            Me_Scale.ScaleX = 1 + (10 - Ticks) / 10
            Me_Scale.ScaleY = 1 + (10 - Ticks) / 10
            Opacity = (10 - Ticks) / 10
        ElseIf Ticks = 11 Then
            Opacity = 1
            Background = Textures.bullet(BulletType, BulletColor)
            IsEnabled = True
            SetCenter()
            If BulletType = 36 OrElse BulletType = 39 Then
                Me_Translate.Y = -8
            ElseIf BulletType = 14 Then
                Me_Translate.Y = -6
            ElseIf BulletType = 66 Then
                Me_Translate.Y = -12
            End If
        ElseIf FadeOutFrame > 0 Then
            If BulletType <= 32 Then
                Background = Textures.bulletbreak(BulletColor, FadeOutFrame \ 4)
            ElseIf Bullettype <= 64 Then
                If BulletColor <= 5 Then
                    Background = Textures.bulletbreak(BulletColor * 2, FadeOutFrame \ 4)
                Else
                    Background = Textures.bulletbreak(BulletColor * 2 + 1, FadeOutFrame \ 4)
                End If
            Else
                If BulletColor = 0 Then
                    Background = Textures.bulletbreak(1, FadeOutFrame \ 4)
                ElseIf BulletColor = 1 Then
                    Background = Textures.bulletbreak(6, FadeOutFrame \ 4)
                ElseIf BulletColor = 2 Then
                    Background = Textures.bulletbreak(9, FadeOutFrame \ 4)
                ElseIf BulletColor = 3 Then
                    Background = Textures.bulletbreak(14, FadeOutFrame \ 4)
                End If
            End If
            Opacity = (32 - FadeOutFrame) / 32
            Me_Scale.ScaleX = 1 + FadeOutFrame / 16
            Me_Scale.ScaleY = 1 + FadeOutFrame / 16
            FadeOutFrame += 1
            If FadeOutFrame >= 32 Then
                Clear()
            End If
        Else
            If BulletType = 66 AndAlso Ticks Mod 30 = 0 Then
                Background = Textures.bullet(66, BulletColor + ((Ticks \ 30) Mod 4) * 4)
            End If
        End If
        If FadeOutFrame = 0 AndAlso BreakCountDown >= 0 Then
            If BreakCountDown = 0 Then
                Break(True)
            End If
            BreakCountDown -= 1
        End If
        If Not IsNothing(Act) AndAlso IsEnabled Then
            Act()
        End If
        X += Speed * Sin(Direction / 180 * PI)
        Y -= Speed * Cos(Direction / 180 * PI)
        Judge()
        If BulletType = 10 Or BulletType = 33 Or BulletType = 65 Then
            Me_Rotate.Angle += 8
        Else
            Me_Rotate.Angle = Direction
        End If
    End Sub
    Public Overridable Sub Judge()
        If IsEnabled Then
            If IsHit(STG.Player) AndAlso STG.Player.IsEnabled Then
                Break(True)
                If Breakable Then
                    IsEnabled = False
                End If
                If STG.Player.Invin <= 0 Then
                    STG.Player.Miss()
                End If
            End If
            If GetDistance(STG.Player) < 48 + HitboxSize AndAlso Not Grazed Then
                STG.Player.Graze()
                Grazed = True
            End If
            If Y < -32 OrElse X > 400 OrElse X < -16 OrElse Y > 480 Then
                If Breakable Then
                    Clear()
                End If
            End If
        End If
    End Sub
    ''' <summary>
    ''' 消弹并产生信仰点
    ''' </summary>
    ''' <param name="Drop">消弹后是否产生信仰点，默认产生</param>
    Public Overridable Sub Break(Optional Drop As Boolean = True, Optional Force As Boolean = False)
        If Breakable OrElse Force Then
            IsEnabled = False
            FadeOutFrame = 1
            If Drop Then
                STG.Objects_Add.Add(New Item(ItemType.PointValue, X, Y))
            End If
        End If
    End Sub
    ''' <summary>
    ''' 使这个子弹朝向某个目标
    ''' </summary>
    ''' <param name="Target"></param>
    Public Sub TurnTo(Target As GameObject)
        Direction = Vector.AngleBetween(New Vector(0, -1), New Vector(X - Target.X, Y - Target.Y)) + 180
    End Sub
    ''' <summary>
    ''' 使这个子弹朝向某个坐标
    ''' </summary>
    ''' <param name="x"></param>
    ''' <param name="y"></param>
    Public Sub TurnTo(x As Double, y As Double)
        Direction = Vector.AngleBetween(New Vector(0, -1), New Vector(Me.X - x, Me.Y - y)) + 180
    End Sub
    Public Class Laser
        Inherits Bullet
        Public Property LaserWidth As Double
        Public Property LaserLength As Double
        Public Property Life As Integer
        ''' <summary>
        ''' 创建新的自机狙激光
        ''' </summary>
        ''' <param name="BulletColor">子弹颜色</param>
        ''' <param name="X">端点X坐标</param>
        ''' <param name="Y">端点Y坐标</param>
        ''' <param name="Width">宽度</param>
        ''' <param name="Length">长度</param>
        ''' <param name="Life">存在时间</param>
        Public Sub New(BulletColor As BulletColor, X As Double, Y As Double, Width As Double, Length As Double, Life As Integer)
            MyBase.New(AgSTG.BulletType.激光, BulletColor, X, Y, 0)
            SoundEffect = Sounds.lazer00
            LaserWidth = Width
            LaserLength = Length
            SetSize(4, Length, 0)
            Background = Textures.bullet(0, BulletColor)
            Me_Rotate.Angle = Direction
            Me_Translate.Y = -Length
            Me.Life = Life
            SoundEffect = Sounds.lazer00
        End Sub
        ''' <summary>
        ''' 创建新的激光
        ''' </summary>
        ''' <param name="BulletColor">子弹颜色</param>
        ''' <param name="X">端点X坐标</param>
        ''' <param name="Y">端点Y坐标</param>
        ''' <param name="Direction">方向</param>
        ''' <param name="Width">宽度</param>
        ''' <param name="Length">长度</param>
        ''' <param name="Life">存在时间</param>
        Public Sub New(BulletColor As BulletColor, X As Double, Y As Double, Direction As Double, Width As Double, Length As Double, Life As Integer)
            MyBase.New(AgSTG.BulletType.激光, BulletColor, X, Y, 0, Direction, 0)
            SoundEffect = Sounds.lazer00
            LaserWidth = Width
            LaserLength = Length
            SetSize(4, Length, 0)
            Background = Textures.bullet(0, BulletColor)
            Me_Rotate.Angle = Direction
            Me_Translate.Y = -Length
            Me.Life = Life
            SoundEffect = Sounds.lazer00
        End Sub
        Public Overrides Sub Render()
            If Ticks > 30 AndAlso Ticks <= 60 Then
                If Ticks = 31 Then
                    Sounds.PlaySound(SoundEffect, 0.2)
                End If
                Width = (Ticks - 30) / 30 * LaserWidth
                Me_Translate.X = -Width / 2

                If Ticks = 60 Then
                    IsEnabled = True
                End If
            End If
            If FadeOutFrame = 0 AndAlso Ticks > 30 Then
                Opacity = 0.8 + 0.2 * Sin(Ticks)
            End If
            If FadeOutFrame = 0 AndAlso BreakCountDown >= 0 Then
                If BreakCountDown = 0 Then
                    Break(True)
                End If
                BreakCountDown -= 1
            End If
            If FadeOutFrame = 0 AndAlso Ticks > Life Then
                Break(False)
            ElseIf FadeOutFrame > 0 Then
                FadeOutFrame += 1
                Width = (30 - FadeOutFrame) / 30
                Me_Translate.X = -Width / 2
                If FadeOutFrame = 30 Then
                    Clear()
                End If
            End If
            Judge()
            If IsEnabled AndAlso Not IsNothing(Act) Then
                Act()
            End If
            Me_Rotate.Angle = Direction
        End Sub
        Public Overrides Sub Judge()
            If IsEnabled AndAlso STG.Player.IsEnabled Then
                If IsHitLaser(X + LaserLength * 0.1 * Sin(Direction / 180 * PI), Y - LaserLength * 0.1 * Cos(Direction / 180 * PI), LaserLength * 0.8, Direction, LaserWidth * 0.5, STG.Player.X, STG.Player.Y) AndAlso STG.Player.Invin <= 0 Then
                    STG.Player.Miss()
                ElseIf IsHitLaser(X, Y, LaserLength, Direction, LaserWidth + 32, STG.Player.X, STG.Player.Y) Then
                    If Ticks Mod 4 = 0 Then
                        STG.Player.Graze()
                    End If
                End If
            End If
        End Sub
        Public Shared Function IsHitLaser(x As Double, y As Double,
                     length As Double, angle As Double,
                     width As Double,
                     px As Double, py As Double) As Boolean
            Dim bx = x + length * Sin(angle / 180 * PI)
            Dim by = y - length * Cos(angle / 180 * PI)
            Dim abx = bx - x
            Dim aby = by - y
            Dim apx = px - x
            Dim apy = py - y
            Dim ab2 = abx * abx + aby * aby
            Dim t = (apx * abx + apy * aby) / ab2
            If t < 0 Then t = 0
            If t > 1 Then t = 1
            Dim cx = x + t * abx
            Dim cy = y + t * aby
            Dim dx = px - cx
            Dim dy = py - cy
            Dim dist2 = dx * dx + dy * dy
            Return dist2 <= (width / 2) * (width / 2)
        End Function
        Public Overrides Sub Break(Optional Drop As Boolean = True, Optional Force As Boolean = False)
            If Breakable OrElse Force Then
                FadeOutFrame = 1
                IsEnabled = False
                If Drop Then
                    STG.Objects_Add.Add(New Item(ItemType.PointValue, X, Y))
                End If
            End If

        End Sub
    End Class
End Class
''' <summary>
''' 枚举子弹种类
''' </summary>
Public Enum BulletType As Byte
    ''' <summary>
    ''' 请勿通过Bullet类创建激光，应使用Bullet.Laser
    ''' </summary>
    激光 = 0

    '1~32：小型子弹（16色）
    鳞弹 = 1
    环弹 = 2
    小玉 = 3
    米弹 = 4
    苦无 = 5
    棱弹 = 6
    札弹 = 7
    座药 = 8
    黑心弹 = 9
    小星弹 = 10
    点弹 = 11
    菌弹 = 12
    小米弹 = 13
    滴弹 = 14

    '33~64：中型子弹(8色)
    星弹 = 33
    中玉 = 34
    蝶弹 = 35
    刀弹 = 36
    椭弹 = 37
    心弹 = 38
    箭头 = 39
    小光玉 = 40
    光玉 = 41

    '65~96：大型子弹（4色）
    大玉 = 65
    炎弹 = 66
End Enum
Public Enum BulletColor As Byte
    灰 = 0
    暗红 = 1
    红 = 2
    紫 = 3
    品红 = 4
    深蓝 = 5
    蓝 = 6
    青 = 7
    天蓝 = 8
    深绿 = 9
    绿 = 10
    黄绿 = 11
    土黄 = 12
    黄 = 13
    橙 = 14
    白 = 15
End Enum