Public Class Form1

    Dim salary, prakan, tax, dissalary, totaldis As Double
    Dim sale, comission, totalsalary As Double
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        salary = tbsal.Text
        prakan = salary * 0.04
        tbsol.Text = prakan
        tax = salary * 0.07
        tbtax.Text = tax
        totaldis = prakan + tax
        tbminus.Text = totaldis
        dissalary = salary - totaldis
        tbmoneyminus.Text = dissalary
        sale = tbsale.Text

        If sale >= 1000000 Then
            tbcomsen.Text = "10%"
            comission = sale * 0.1
            tbcom.Text = comission
        ElseIf sale >= 700000 And sale < 10000000 Then
            tbcomsen.Text = "7%"
            comission = sale * 0.07
            tbcom.Text = comission
        ElseIf sale >= 500000 And sale < 700000 Then
            tbcomsen.Text = "5%"
            comission = sale * 0.05
            tbcom.Text = comission
        ElseIf sale >= 400000 And sale < 500000 Then
            tbcomsen.Text = "3%"
            comission = sale * 0.03
            tbcom.Text = comission
        ElseIf sale >= 300000 And sale < 400000 Then
            tbcomsen.Text = "2%"
            comission = sale * 0.02
            tbcom.Text = comission
        Else
            tbcomsen.Text = "0%"
            comission = 0
            tbcom.Text = comission
        End If

        totalsalary = dissalary + comission
        tballmoney.Text = totalsalary
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        tbsol.Text = ""
        tbtax.Text = ""
        tbmoneyminus.Text = ""
        tbcomsen.Text = ""
        tbcom.Text = ""
        tballmoney.Text = ""
    End Sub
End Class
