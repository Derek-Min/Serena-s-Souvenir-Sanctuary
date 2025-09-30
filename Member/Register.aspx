<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="Member_Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">
    <div class="container py-4">
        <h2 class="section-title">Member Registration</h2>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="text-danger" />
        <div class="row">
            <div class="col-lg-6">
                <div class="mb-3">
                    <label class="form-label" for="txtFullName">Full Name</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control form-field"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ErrorMessage="Full name required" CssClass="text-danger" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtEmail">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-field" TextMode="Email"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email required" CssClass="text-danger" />
                    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" 
                        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Invalid email format" CssClass="text-danger" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPhone">Phone</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control form-field"></asp:TextBox>
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtPassword">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control form-field" TextMode="Password"></asp:TextBox>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password required" CssClass="text-danger" />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="txtConfirm">Confirm Password</label>
                    <asp:TextBox ID="txtConfirm" runat="server" CssClass="form-control form-field" TextMode="Password"></asp:TextBox>
                    <asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" ErrorMessage="Passwords must match" CssClass="text-danger" />
                </div>
                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary" OnClick="btnRegister_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="ms-3"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>

