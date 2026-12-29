<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentList.aspx.cs" Inherits="StudentManagmentSystem.StudentList" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link href="StyleSheet1.css" rel="StyleSheet" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Student List</h2>
            <asp:GridView ID="GvStudents" runat="server" CssClass="GridView" AutoGenerateColumns="False" DatakeyNames="id" OnRowDeleting ="GvStudents_RowDeleting" >
                <Columns>
                    <asp:BoundField HeaderText="Id"  DataField="Id"/>
                    <asp:BoundField HeaderText="Name" DataField="Name"/>
                    <asp:BoundField HeaderText="Age" DataField="Age" />
                    <asp:BoundField HeaderText="Class"  DataField="Class"/>
                    <asp:BoundField HeaderText="Email" DataField="Email" />

                    <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:HyperLink  ID="HLEdit" runat="server"  NavigateUrl='<%# "EditStudent.aspx?id="+Eval("Id")%>' Text="Edit"></asp:HyperLink>
                    </ItemTemplate>
                     </asp:TemplateField>

                    <asp:CommandField HeaderText="Delete" ShowDeleteButton="true"/>
                </Columns>
            </asp:GridView>

            <br /><br />
            <asp:Button ID="BtnAdd" runat="server" Text="Add Student"  OnClick="BtnAdd_Click" /><br /><br />
            <asp:Label ID="LblMessage" runat="server" ></asp:Label>
        </div>
    </form>
</body>
</html>
