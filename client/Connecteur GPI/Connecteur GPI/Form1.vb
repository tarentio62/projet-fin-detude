Imports System.Net
Imports System.Data
Imports System.IO
Imports System.Net.NetworkInformation


Public Class Form1



    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load


        Dim ComputerName As String = Mid(My.User.Name, 1, My.User.Name.IndexOf("\"))
        Dim UserName As String = Mid(My.User.Name, My.User.Name.IndexOf("\") + 2, Len(My.User.Name))
        Dim ConnectionReseau As Boolean = My.Computer.Network.IsAvailable
        Dim SystemeExploitation As String = My.Computer.Info.OSFullName
        Dim IPlan = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName).AddressList(0).ToString
        Dim chemin = (TextBox1.Text)



        poste.Text = ComputerName
        session.Text = UserName
        statut.Text = ConnectionReseau
        systeme.Text = SystemeExploitation
        ip.Text = IPlan

        If My.Computer.FileSystem.DirectoryExists(chemin) = True Then
            If My.Computer.FileSystem.FileExists(chemin + "\" + ComputerName) = False Then

                Dim sw As New StreamWriter(chemin + "\" + ComputerName)
                sw.WriteLine(ComputerName)
                sw.WriteLine(UserName)
                sw.WriteLine(SystemeExploitation)
                sw.WriteLine(IPlan)
                sw.WriteLine("1")
                sw.Close()
            Else
                My.Computer.FileSystem.DeleteFile(chemin + "\" + ComputerName)
                Dim sw As New StreamWriter(chemin + "\" + ComputerName)
                sw.WriteLine(ComputerName)
                sw.WriteLine(UserName)
                sw.WriteLine(SystemeExploitation)
                sw.WriteLine(IPlan)
                sw.WriteLine("1")
                sw.Close()

            End If
        Else

            MsgBox("veuillez saisir un chemin correct pour le serveur !")
        End If

    End Sub

    Private Sub refreshinfo_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles refreshinfo.Tick
        Dim ComputerName As String = Mid(My.User.Name, 1, My.User.Name.IndexOf("\"))
        Dim UserName As String = Mid(My.User.Name, My.User.Name.IndexOf("\") + 2, Len(My.User.Name))
        Dim ConnectionReseau As Boolean = My.Computer.Network.IsAvailable
        Dim SystemeExploitation As String = My.Computer.Info.OSFullName
        Dim IPlan = System.Net.Dns.GetHostByName(System.Net.Dns.GetHostName).AddressList(0).ToString

        poste.Text = ComputerName
        session.Text = UserName
        statut.Text = ConnectionReseau
        systeme.Text = SystemeExploitation
        ip.Text = IPlan
        Dim chemin = (TextBox1.Text)

        If My.Computer.FileSystem.DirectoryExists(chemin) = True Then
            If My.Computer.FileSystem.FileExists(chemin + "\" + ComputerName) = False Then

                Dim sw As New StreamWriter(chemin + "\" + ComputerName)
                sw.WriteLine(ComputerName)
                sw.WriteLine(UserName)
                sw.WriteLine(SystemeExploitation)
                sw.WriteLine(IPlan)
                sw.WriteLine("1")
                sw.Close()
            Else
                My.Computer.FileSystem.DeleteFile(chemin + "\" + ComputerName)
                Dim sw As New StreamWriter(chemin + "\" + ComputerName)
                sw.WriteLine(ComputerName)
                sw.WriteLine(UserName)
                sw.WriteLine(SystemeExploitation)
                sw.WriteLine(IPlan)
                sw.WriteLine("1")
                sw.Close()

            End If


        Else

            MsgBox("veuillez saisir un chemin correct pour le serveur !")
        End If

    End Sub

    Private Sub PictureBox1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PictureBox1.Click

        If TextBox1.Visible = True Then
            TextBox1.Visible = False

        Else
            TextBox1.Visible = True

        End If

    End Sub







    Private Sub Form1_Resize(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Resize
        Dim f As Form = sender

        If f.WindowState = FormWindowState.Minimized Then
            Me.Hide()
            NotifyIcon1.Visible = True

        End If
    End Sub

    Private Sub NotifyIcon1_MouseDoubleClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles NotifyIcon1.MouseDoubleClick
        Me.Show()
        Me.WindowState = FormWindowState.Normal
        NotifyIcon1.Visible = False

    End Sub
End Class
