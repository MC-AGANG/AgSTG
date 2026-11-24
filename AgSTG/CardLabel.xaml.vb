Imports ResourcePack
Public Class CardLabel
    Public FadeInFrame As Integer
    Public FadeOutFrame As Integer
    Private scah(5, 5) As Rectangle
    Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs)
        bg.Fill = Textures.cardlabelbg
        failed.Fill = Textures.labelfailed
        getbonus.Fill = Textures.getbonus
        bonusfailed.Fill = Textures.bonusfailed
        NL_Score.Textures = Textures.number(4)
        NL_History.Textures = Textures.number(4)
        scar1.Fill = Textures.spellattack
        scar2.Fill = Textures.spellattack
        scar3.Fill = Textures.spellattack
        scar4.Fill = Textures.spellattack
        scar5.Fill = Textures.spellattack
        scar6.Fill = Textures.spellattack
        scar7.Fill = Textures.spellattack
        scar8.Fill = Textures.spellattack
        scar11.Fill = Textures.spellattack
        scar12.Fill = Textures.spellattack
        scar13.Fill = Textures.spellattack
        scar14.Fill = Textures.spellattack
        scar15.Fill = Textures.spellattack
        scar16.Fill = Textures.spellattack
        scar17.Fill = Textures.spellattack
        scar18.Fill = Textures.spellattack
        scar21.Fill = Textures.spellattack
        scar22.Fill = Textures.spellattack
        scar23.Fill = Textures.spellattack
        scar24.Fill = Textures.spellattack
        scar25.Fill = Textures.spellattack
        scar26.Fill = Textures.spellattack
        scar27.Fill = Textures.spellattack
        scar28.Fill = Textures.spellattack
        Dim scah_r As New RotateTransform With {
            .CenterX = 64,
            .CenterY = 8,
            .Angle = -15
        }
        For y = 0 To 5
            For x = 0 To 5
                scah(x, y) = New Rectangle With {
                    .Fill = Textures.spellattack,
                    .Height = 16,
                    .Width = 128,
                    .RenderTransform = scah_r
                }
                scarea.Children.Add(scah(x, y))
                Canvas.SetLeft(scah(x, y), 100 * x - 128)
                Canvas.SetTop(scah(x, y), 160 + y * 32 - x * 28)
            Next
        Next
    End Sub
    Public Sub Render()
        If FadeInFrame > 60 Then
            FadeInFrame -= 1
            cn_scale.ScaleX = (FadeInFrame - 60) / 15 + 1
            cn_scale.ScaleY = (FadeInFrame - 60) / 15 + 1
            cardname.Opacity = (90 - FadeInFrame) / 60 + 0.5
        ElseIf FadeInFrame > 30 Then
            FadeInFrame -= 1
            cn_translate.Y -= 12
        ElseIf FadeInFrame > 0 Then
            FadeInFrame -= 1
            bg.Opacity = (30 - FadeInFrame) / 30
            NL_Score.Opacity = (30 - FadeInFrame) / 30
            NL_History.Opacity = (30 - FadeInFrame) / 30
        End If
        If FadeInFrame > 0 Then
            scarea.Opacity = FadeInFrame / 200
            Sca_Render()
        End If
        If FadeOutFrame > 0 Then
            FadeOutFrame -= 1
            If FadeOutFrame = 0 Then
                Visibility = Visibility.Hidden
            End If
        ElseIf FadeOutFrame < 0 Then
            FadeOutFrame += 1
            If FadeOutFrame = 0 Then
                Visibility = Visibility.Hidden
            End If
        End If
        If bonusfailed.Opacity <> 0 Then
            If bonusfailed.Opacity > 0.02 Then
                bonusfailed.Opacity -= 0.01
            Else
                bonusfailed.Opacity = 0
            End If
        End If
        If getbonus.Opacity <> 0 Then
            If getbonus.Opacity > 0.02 Then
                getbonus.Opacity -= 0.01
            Else
                getbonus.Opacity = 0
            End If
        End If
    End Sub

    Public Sub Update(Score As Long)
        If Score = 0 Then
            NL_Score.Visibility = Visibility.Hidden
            If FadeOutFrame = 0 Then
                failed.Visibility = Visibility.Visible
            End If

        Else
            failed.Visibility = Visibility.Hidden
            If FadeOutFrame = 0 Then
                NL_Score.Visibility = Visibility.Visible
                NL_Score.Update(Score)
                NL_History.Visibility = Visibility.Visible
            End If
        End If
    End Sub
    Public Sub Show(CardName As String, Optional Illustration As ImageBrush = Nothing)
        Visibility = Visibility.Visible
        Me.cardname.Content = CardName
        bg.Visibility = Visibility.Visible
        Me.cardname.Visibility = Visibility.Visible
        FadeInFrame = 90
        cn_scale.ScaleX = 3
        cn_scale.ScaleY = 3
        Me.cardname.Opacity = 0
        bg.Opacity = 0
        cn_translate.Y = 360
        NL_Score.Visibility = Visibility.Visible
        NL_Score.Opacity = 0
        NL_History.Update("")
        FadeOutFrame = 0
        failed.Visibility = Visibility.Hidden
        Sounds.PlaySound(Sounds.cat00, 0.8)
        If Illustration Is Nothing Then
            IB_Illustration.ImageSource = Nothing
        Else
            IB_Illustration.ImageSource = Illustration.ImageSource
        End If
    End Sub
    Public Sub Show(CardName As String, history As String, Optional Illustration As ImageBrush = Nothing)
        Visibility = Visibility.Visible
        Me.cardname.Content = CardName
        bg.Visibility = Visibility.Visible
        Me.cardname.Visibility = Visibility.Visible
        FadeInFrame = 90
        cn_scale.ScaleX = 3
        cn_scale.ScaleY = 3
        Me.cardname.Opacity = 0
        bg.Opacity = 0
        cn_translate.Y = 360
        NL_Score.Visibility = Visibility.Visible
        NL_Score.Opacity = 0
        NL_History.Visibility = Visibility.Visible
        NL_History.Opacity = 0
        NL_History.Update(history)
        FadeOutFrame = 0
        failed.Visibility = Visibility.Hidden
        Sounds.PlaySound(Sounds.cat00, 0.8)
        If Illustration Is Nothing Then
            IB_Illustration.ImageSource = Nothing
        Else
            IB_Illustration.ImageSource = Illustration.ImageSource
        End If
    End Sub
    Public Sub Success()
        FadeOutFrame = 120
        bg.Visibility = Visibility.Hidden
        cardname.Visibility = Visibility.Hidden
        failed.Visibility = Visibility.Hidden
        NL_Score.Visibility = Visibility.Hidden
        NL_History.Visibility = Visibility.Hidden
        getbonus.Opacity = 1
    End Sub
    Public Sub Fail()
        FadeOutFrame = -120
        bg.Visibility = Visibility.Hidden
        cardname.Visibility = Visibility.Hidden
        failed.Visibility = Visibility.Hidden
        NL_Score.Visibility = Visibility.Hidden
        NL_History.Visibility = Visibility.Hidden
        bonusfailed.Opacity = 1
    End Sub
    Public Sub Sca_Render()
        r1_r.Angle += 2
        r2_r.Angle += 2
        r3_r.Angle += 2
        r4_r.Angle += 2
        r5_r.Angle += 2
        r6_r.Angle += 2
        r7_r.Angle += 2
        r8_r.Angle += 2
        r11_r.Angle += 2
        r12_r.Angle += 2
        r13_r.Angle += 2
        r14_r.Angle += 2
        r15_r.Angle += 2
        r16_r.Angle += 2
        r17_r.Angle += 2
        r18_r.Angle += 2
        r21_r.Angle -= 3
        r22_r.Angle -= 3
        r23_r.Angle -= 3
        r24_r.Angle -= 3
        r25_r.Angle -= 3
        r26_r.Angle -= 3
        r27_r.Angle -= 3
        r28_r.Angle -= 3
        For x = 0 To 5
            For y = 0 To 5
                Canvas.SetLeft(scah(x, y), Canvas.GetLeft(scah(x, y)) + 2 * Math.Cos(15 / 180 * Math.PI))
                Canvas.SetTop(scah(x, y), Canvas.GetTop(scah(x, y)) - 2 * Math.Sin(15 / 180 * Math.PI))
                If Canvas.GetLeft(scah(x, y)) > 400 Then
                    Canvas.SetLeft(scah(x, y), Canvas.GetLeft(scah(x, y)) - 600)
                    Canvas.SetTop(scah(x, y), Canvas.GetTop(scah(x, y)) + 166)
                End If
            Next
        Next
        If FadeInFrame >= 75 Then
            Canvas.SetLeft(RC_Illustration, 384 - (90 - FadeInFrame) * 25)
            Canvas.SetTop(RC_Illustration, -75 + (90 - FadeInFrame) * 5)
            CV_Illustration.Opacity = (90 - FadeInFrame) * 0.05
        ElseIf FadeInFrame >= 15 Then
            Canvas.SetLeft(RC_Illustration, 9 - (75 - FadeInFrame) * 4)
            Canvas.SetTop(RC_Illustration, 75 - FadeInFrame)
        Else
            Canvas.SetLeft(RC_Illustration, -231 - (15 - FadeInFrame) * 25)
            Canvas.SetTop(RC_Illustration, 15 + (15 - FadeInFrame) * 5)
            CV_Illustration.Opacity = (FadeInFrame - 1) * 0.05
        End If
    End Sub
End Class
