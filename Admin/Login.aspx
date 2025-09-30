<%@ Page Title="Admin Login" Language="C#"
    MasterPageFile="~/MaterPages/Site.master"
    AutoEventWireup="true" CodeFile="Login.aspx.cs"
    Inherits="Admin_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-4" style="max-width:480px;">
    <h2 class="section-title">Admin Login</h2>

    <div class="mb-3">
      <label for="txtEmail" class="form-label">Email</label>
      <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
    </div>

    <div class="mb-3">
      <label for="txtPassword" class="form-label">Password</label>
      <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" />
    </div>

    <asp:Button ID="btnLogin" runat="server" Text="Login"
                CssClass="btn btn-primary" OnClick="btnLogin_Click" />
    <asp:Label ID="lblMsg" runat="server" CssClass="ms-2"></asp:Label>
  </div>
</asp:Content>
