<%@ Page Title="" Language="C#" MasterPageFile="~/MaterPages/Site.master" AutoEventWireup="true" CodeFile="Profile.aspx.cs" Inherits="Member_Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" Runat="Server">

     <div class="container py-4">

        <h2 class="section-title">My Profile</h2>

        <asp:DetailsView ID="dvProfile" runat="server" AutoGenerateRows="False" DefaultMode="Edit" CssClass="table table-bordered w-auto">

            <Fields>
                <asp:BoundField DataField="fullname" HeaderText="Full Name" />
                <asp:BoundField DataField="email" HeaderText="Email" ReadOnly="True" />
                <asp:BoundField DataField="phone" HeaderText="Phone" />
                <asp:CommandField ShowEditButton="True" />
            </Fields>

        </asp:DetailsView>
        <asp:Label ID="lblProfile" runat="server"></asp:Label>
    </div>

</asp:Content>

