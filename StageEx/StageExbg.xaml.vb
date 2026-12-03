Imports ResourcePack.TH07
Public Class StageExbg
    Public Ticks As Long = 0
    Private Sub UserControl_Loaded(sender As Object, e As RoutedEventArgs)
        t1.Brush = Textures.st07a
        t2.Brush = Textures.st07a
        t3.Brush = Textures.st07a

        t11.Brush = Textures.st07b
        t12.Brush = Textures.st07b
        t13.Brush = Textures.st07b
        t14.Brush = Textures.st07b
        t15.Brush = Textures.st07b
        t16.Brush = Textures.st07b
        t17.Brush = Textures.st07b
        t18.Brush = Textures.st07b
        t19.Brush = Textures.st07b
        t20.Brush = Textures.st07b
        t21.Brush = Textures.st07b
        t22.Brush = Textures.st07b
        t23.Brush = Textures.st07b
        t24.Brush = Textures.st07b
        t25.Brush = Textures.st07b
        t26.Brush = Textures.st07b
        t27.Brush = Textures.st07b
        t28.Brush = Textures.st07b
        t29.Brush = Textures.st07b
        t30.Brush = Textures.st07b
        t31.Brush = Textures.st07b
        t32.Brush = Textures.st07b
        t33.Brush = Textures.st07b
        t34.Brush = Textures.st07b
        t35.Brush = Textures.st07b
        t36.Brush = Textures.st07b
        t37.Brush = Textures.st07b
        t38.Brush = Textures.st07b
        t39.Brush = Textures.st07b
        t40.Brush = Textures.st07b
        t41.Brush = Textures.st07b
        t42.Brush = Textures.st07b
        t51.Brush = Textures.st07b
        t52.Brush = Textures.st07b
        t53.Brush = Textures.st07b
        t54.Brush = Textures.st07b
        t55.Brush = Textures.st07b
        t56.Brush = Textures.st07b
        t57.Brush = Textures.st07b
        t58.Brush = Textures.st07b
        t59.Brush = Textures.st07b
        t60.Brush = Textures.st07b
        t61.Brush = Textures.st07b
        t62.Brush = Textures.st07b
        t63.Brush = Textures.st07b
        t64.Brush = Textures.st07b
        t65.Brush = Textures.st07b
        t66.Brush = Textures.st07b
        t67.Brush = Textures.st07b
        t68.Brush = Textures.st07b
        t69.Brush = Textures.st07b
        t70.Brush = Textures.st07b
        t71.Brush = Textures.st07b
        t72.Brush = Textures.st07b
        t73.Brush = Textures.st07b
        t74.Brush = Textures.st07b
        t75.Brush = Textures.st07b
        t76.Brush = Textures.st07b
        t77.Brush = Textures.st07b
        t78.Brush = Textures.st07b
        t79.Brush = Textures.st07b
        t80.Brush = Textures.st07b
        t81.Brush = Textures.st07b
        t82.Brush = Textures.st07b
        t91.Brush = Textures.st07b
        t92.Brush = Textures.st07b
        t93.Brush = Textures.st07b
        t94.Brush = Textures.st07b
        t95.Brush = Textures.st07b
        t96.Brush = Textures.st07b
        t97.Brush = Textures.st07b
        t98.Brush = Textures.st07b
        t99.Brush = Textures.st07b
        t100.Brush = Textures.st07b
        t101.Brush = Textures.st07b
        t102.Brush = Textures.st07b
        t103.Brush = Textures.st07b
        t104.Brush = Textures.st07b
        t105.Brush = Textures.st07b
        t106.Brush = Textures.st07b
        t107.Brush = Textures.st07b
        t108.Brush = Textures.st07b
        t109.Brush = Textures.st07b
        t110.Brush = Textures.st07b
        t111.Brush = Textures.st07b
        t112.Brush = Textures.st07b
        t113.Brush = Textures.st07b
        t114.Brush = Textures.st07b
        t115.Brush = Textures.st07b
        t116.Brush = Textures.st07b
        t117.Brush = Textures.st07b
        t118.Brush = Textures.st07b
        t119.Brush = Textures.st07b
        t120.Brush = Textures.st07b
        t121.Brush = Textures.st07b
        t122.Brush = Textures.st07b
    End Sub
    Public Sub Render()
        If Ticks = 0 Then
            ResourcePack.Sounds.StopSound(ResourcePack.Sounds.CurrentMusic)
            ResourcePack.Sounds.PlayMusic(Sounds.mu14)
            ResourcePack.Sounds.CurrentMusic = Sounds.mu14
        End If
        Ticks += 1
        RenderBackground()
    End Sub
    Public Sub RenderBackground()
        camera.Position = New Media3D.Point3D(camera.Position.X + 0.025, camera.Position.Y, camera.Position.Z)
        If camera.Position.X > 6 Then
            camera.Position = New Media3D.Point3D(camera.Position.X - 8, camera.Position.Y, camera.Position.Z)
        End If
    End Sub
End Class
