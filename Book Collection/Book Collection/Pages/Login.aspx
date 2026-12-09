<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Book_Collection.Pages.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title>登录</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:TextBox ID="txtUsername" runat="server" placeholder="用户名"></asp:TextBox><br />
            <asp:TextBox ID="txtpassword" runat="server" placeholder="密码" TextMode="Password"></asp:TextBox>
            <asp:Button ID="btnLogin" runat="server" Text="登录" OnClick="btnLogin_Click" /><br />
            <asp:Label ID="lblError" runat="server" Text=""></asp:Label>

            <asp:CheckBox ID="chkBorrowed" runat="server" Text="是否已借阅" AutoPostBack="true" OnCheckedChanged="chkIsBorrowed_CheckedChanged" />

            <asp:RadioButton ID="rb7Days" runat="server" GroupName="BorrowPeriod" Text="7天" Checked="true"/>
            <asp:RadioButton ID="rb14Days" runat="server" GroupName="BorrowPeriod" Text="14天" />
            <asp:Button ID="btnConfirm" runat="server" Text="确认" OnClick="btnConfirm_Click" />

        

            <asp:DropDownList ID="ddlUserType" runat="server">
                <asp:ListItem Text="普通用户" Value="1"></asp:ListItem>
                <asp:ListItem Text="特殊用户" Value="2"></asp:ListItem>
                <asp:ListItem Text="管理员" Value="3"></asp:ListItem>
            </asp:DropDownList>

            <asp:FileUpload ID="fileCover" runat="server" />
            <asp:Button ID="btnUpload" runat="server" Text="上传封面" OnClick="btnUpload_Click" />

            <asp:Button ID="btnOk" runat="server" Text="普通按钮" OnClick="btnOk_Click" />
            <asp:LinkButton ID="btnDel" runat="server" Text="删除" OnClick="btnDel_Click" />
            <asp:Image ID="imgBtn" runat="server" ImageUrl="~/Uploads/picture.png" OnClick="imgBtn_Click" />

            

        </div>
    </form>
</body>
</html>
