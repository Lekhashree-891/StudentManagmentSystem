<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditStudent.aspx.cs" Inherits="StudentManagmentSystem.EditStudent" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="StyleSheet1.css" rel="StyleSheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Edit Student</h2>
            <table>
                <tr>
                    <td>Name</td>
                    <td>
                        <asp:TextBox ID="TxtName" runat="server"  ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>Age</td>
                    <td>
                        <asp:TextBox ID="TxtAge" runat="server"   ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>Class</td>
                    <td>
                        <asp:TextBox ID="TxtClass" runat="server"   ></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>Email</td>
                    <td>
                        <asp:TextBox ID="TxtEmail" runat="server"  ></asp:TextBox>
                    </td>
                </tr>

                

                <tr>
                    <td>Message</td>
                    <td>
                        <asp:Label ID="LblMessage" runat="server" ></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="BtnEdit" runat="server" Text="Edit"    OnClick="BtnEdit_Click" />
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="BtnCancel" runat="server" Text="Cancel" OnClick="BtnCancel_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
