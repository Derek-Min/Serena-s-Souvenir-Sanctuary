<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Member_Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">

    <div class="container py-4" style="max-width:480px;">

        <h2 class="section-title">Member Login</h2>

        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger" />
        <div class="mb-3">
            <label for="txtEmail" class="form-label">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-field" TextMode="Email"></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email required" CssClass="text-danger" />
        </div>

        <div class="mb-3">
            <label for="txtPassword" class="form-label">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control form-field" TextMode="Password"></asp:TextBox>
            <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password required" CssClass="text-danger" />
        </div>

        <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="ms-3"></asp:Label>

    </div>
</asp:Content>

